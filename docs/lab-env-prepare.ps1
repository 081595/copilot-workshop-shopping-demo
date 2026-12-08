# lab-env-prepare.ps1
# 用途：準備 GitHub Copilot 工作坊整天課程的 Lab 環境（僅適用 Windows 10／11）。
# 第一段（Python 暖身，copilot-workshop-command）與第二段（購物網站 SDD，copilot-workshop-shopping-demo）
# 使用同一支腳本，內容完全相同。
# 會用 winget 安裝下列工具（已安裝的會略過）：
#   Git（clone 與 npx skills add 需要）、.NET 10 SDK、Node.js LTS（提供 npx）、
#   Python 3.13（提供 Windows 的 py 啟動器）、PowerShell 7、uv、
#   VS Code Insiders、GitHub Copilot CLI
# 另外用 uv 安裝 Specify CLI（specify-cli 1.4.8，Spec Kit 的命令列工具，已安裝則略過）。
# 不安裝 Docker：教室電腦有硬碟還原（重開機即還原），而 Docker 需要 Hyper-V／WSL 2、重開機與 BIOS 虛擬化設定，
# 無法在教室環境安裝；教室電腦已預裝 SQL Server（Windows 原生版），直接使用即可。
# 任何步驟失敗時以非 0 結束碼結束。
#
# 執行方式（請以「系統管理員」身分開啟 PowerShell，在 repo 根目錄執行）：
#   powershell -ExecutionPolicy Bypass -File docs\lab-env-prepare.ps1
# 不需要改系統的執行原則；-ExecutionPolicy Bypass 只對這次執行有效。
#
# 沒有 winget 時的手動安裝備案：
#   Git              https://git-scm.com/download/win
#   .NET 10 SDK      https://dotnet.microsoft.com/download/dotnet/10.0（請選 SDK，不是 Runtime）
#   Node.js LTS      https://nodejs.org/
#   Python 3.13      https://www.python.org/downloads/windows/（安裝時請勾選 py 啟動器）
#   uv               https://docs.astral.sh/uv/getting-started/installation/（或 winget install --id astral-sh.uv -e）
#   Specify CLI      uv tool install specify-cli==1.4.8（需先裝好 uv；裝完重開終端機，用 specify version 確認）
#   PowerShell 7     https://aka.ms/powershell-release?tag=stable
#   VS Code Insiders https://code.visualstudio.com/insiders/
#   Copilot CLI      npm install -g @github/copilot（需要 Node.js 22 以上）

$ErrorActionPreference = 'Stop'

function Write-Step($msg) { Write-Host "==> $msg" -ForegroundColor Cyan }
function Write-Ok($msg)   { Write-Host "    $msg" -ForegroundColor Green }
function Fail($msg)       { Write-Host "錯誤：$msg" -ForegroundColor Red; exit 1 }

# winget「已安裝／沒有可用的更新」結束碼，視為成功
$WINGET_ALREADY_INSTALLED = -1978335189

# 檢查 winget
Write-Step '檢查 winget 是否可用'
if (-not (Get-Command winget -ErrorAction SilentlyContinue)) {
    Fail '找不到 winget，請先從 Microsoft Store 安裝或更新「應用程式安裝程式（App Installer）」，或依檔頭的連結手動安裝。'
}
Write-Ok 'winget 可用'

# 判斷 winget 套件是否已安裝
function Test-WingetInstalled($id) {
    winget list --id $id --exact --accept-source-agreements *> $null
    return ($LASTEXITCODE -eq 0)
}

# 安裝 winget 套件（已安裝則略過）；$command 有值時，若該指令已存在也略過
function Install-WingetPackage($id, $name, $command) {
    Write-Step "安裝 $name"
    if ($command -and (Get-Command $command -ErrorAction SilentlyContinue)) {
        Write-Ok "$name 已安裝（找到 $command 指令），略過"
        return
    }
    if (Test-WingetInstalled $id) {
        Write-Ok "$name 已安裝，略過"
        return
    }
    winget install --id $id --exact --silent --accept-package-agreements --accept-source-agreements
    if ($LASTEXITCODE -ne 0 -and $LASTEXITCODE -ne $WINGET_ALREADY_INSTALLED) {
        Fail "$name 安裝失敗（winget 結束碼 $LASTEXITCODE），請改用檔頭的連結手動安裝。"
    }
    Write-Ok "$name 安裝完成"
}

# 找出 uv.exe：剛裝完的 uv 還不在這個 session 的 PATH，所以先重新讀取機器與使用者的 PATH，
# 找不到再去 winget 的連結資料夾與套件資料夾找
function Find-Uv {
    $machine = [Environment]::GetEnvironmentVariable('Path', 'Machine')
    $user    = [Environment]::GetEnvironmentVariable('Path', 'User')
    $env:Path = (@($env:Path, $machine, $user) | Where-Object { $_ }) -join ';'
    $cmd = Get-Command uv -ErrorAction SilentlyContinue
    if ($cmd) { return $cmd.Source }
    $candidates = @()
    if ($env:LOCALAPPDATA) {
        $candidates += Join-Path $env:LOCALAPPDATA 'Microsoft\WinGet\Links\uv.exe'
        $candidates += @(Get-ChildItem (Join-Path $env:LOCALAPPDATA 'Microsoft\WinGet\Packages') -Recurse -Filter uv.exe -ErrorAction SilentlyContinue | ForEach-Object { $_.FullName })
    }
    if ($env:USERPROFILE) { $candidates += Join-Path $env:USERPROFILE '.local\bin\uv.exe' }
    foreach ($c in $candidates) { if ($c -and (Test-Path $c)) { return $c } }
    return $null
}

# 安裝 Specify CLI（Spec Kit 命令列工具）：版本釘選 1.4.8，與 repo 初始化時一致。
# 找不到 uv 或安裝失敗時不讓整支腳本失敗，只提示學員重開終端機後手動執行。
$SpecifyVersion = '1.4.8'
function Install-SpecifyCli {
    Write-Step "安裝 Specify CLI（specify-cli $SpecifyVersion）"
    if (Get-Command specify -ErrorAction SilentlyContinue) {
        Write-Ok 'Specify CLI 已安裝（找到 specify 指令），略過'
        return
    }
    $uv = Find-Uv
    if (-not $uv) {
        Write-Host '    找不到 uv（可能要重開終端機才找得到）。請重開 PowerShell 後手動執行：' -ForegroundColor Yellow
        Write-Host "      uv tool install specify-cli==$SpecifyVersion" -ForegroundColor Yellow
        return
    }
    # uv 會把進度寫到 stderr；Windows PowerShell 5.1 在 Stop 模式下會把它當成錯誤，所以這裡暫時改成 Continue
    $prev = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    try {
        & $uv tool install "specify-cli==$SpecifyVersion" 2>&1 | ForEach-Object { Write-Host "    $_" }
        if ($LASTEXITCODE -ne 0) {
            Write-Host "    Specify CLI 安裝失敗（uv 結束碼 $LASTEXITCODE）。請重開 PowerShell 後手動執行：uv tool install specify-cli==$SpecifyVersion" -ForegroundColor Yellow
            return
        }
        # 把 uv 的工具資料夾（%USERPROFILE%\.local\bin）加進使用者 PATH，重開終端機後才找得到 specify
        & $uv tool update-shell 2>&1 | ForEach-Object { Write-Host "    $_" }
        Write-Ok "Specify CLI 安裝完成（重開終端機後執行 specify version 確認）"
    } catch {
        Write-Host "    Specify CLI 安裝時發生錯誤：$($_.Exception.Message)。請重開 PowerShell 後手動執行：uv tool install specify-cli==$SpecifyVersion" -ForegroundColor Yellow
    } finally {
        $ErrorActionPreference = $prev
    }
}

Install-WingetPackage 'Git.Git'                              'Git'
Install-WingetPackage 'Microsoft.DotNet.SDK.10'              '.NET 10 SDK'
Install-WingetPackage 'OpenJS.NodeJS.LTS'                    'Node.js LTS'
Install-WingetPackage 'Python.Python.3.13'                   'Python 3.13'
Install-WingetPackage 'Microsoft.PowerShell'                 'PowerShell 7（Playwright 瀏覽器安裝需要 pwsh）' 'pwsh'
Install-WingetPackage 'astral-sh.uv'                         'uv（Python 套件與工具管理，用來安裝 Specify CLI）' 'uv'
Install-WingetPackage 'Microsoft.VisualStudioCode.Insiders'  'VS Code Insiders'
Install-WingetPackage 'GitHub.Copilot'                       'GitHub Copilot CLI' 'copilot'

Install-SpecifyCli

Write-Host ''
Write-Host '全部完成！請重新開啟終端機，讓新的 PATH 生效。' -ForegroundColor Green
Write-Host '第一段（Python 暖身）：在 copilot-workshop-command 執行 `py -m cart_demo`，應印出應付 908 元的收據。' -ForegroundColor Green
Write-Host '第二段（購物網站）：執行 `specify version` 確認 Specify CLI 可用（應顯示 1.4.8）。' -ForegroundColor Green
Write-Host '兩邊都請執行 `copilot` 啟動 Copilot CLI。第一次啟動時，請輸入 /login，依畫面指示登入你的 GitHub 帳號。' -ForegroundColor Yellow
exit 0
