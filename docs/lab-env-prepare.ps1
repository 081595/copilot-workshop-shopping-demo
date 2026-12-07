# lab-env-prepare.ps1
# 用途：準備 GitHub Copilot 工作坊的 Lab 環境（僅適用 Windows 10／11）。
# 會用 winget 安裝下列工具（已安裝的會略過）：
#   Git（含 Git Bash，Spec Kit 指令需要）、.NET 10 SDK、Node.js LTS、Python 3.13、PowerShell 7、
#   VS Code Insiders、GitHub Copilot CLI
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
#   Python 3.13      https://www.python.org/downloads/windows/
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

Install-WingetPackage 'Git.Git'                              'Git（含 Git Bash）'
Install-WingetPackage 'Microsoft.DotNet.SDK.10'              '.NET 10 SDK'
Install-WingetPackage 'OpenJS.NodeJS.LTS'                    'Node.js LTS'
Install-WingetPackage 'Python.Python.3.13'                   'Python 3.13'
Install-WingetPackage 'Microsoft.PowerShell'                 'PowerShell 7（Playwright 瀏覽器安裝需要 pwsh）' 'pwsh'
Install-WingetPackage 'Microsoft.VisualStudioCode.Insiders'  'VS Code Insiders'
Install-WingetPackage 'GitHub.Copilot'                       'GitHub Copilot CLI' 'copilot'

Write-Host ''
Write-Host '全部完成！請重新開啟終端機，讓新的 PATH 生效。' -ForegroundColor Green
Write-Host '再執行 `copilot` 啟動 Copilot CLI。' -ForegroundColor Green
Write-Host '第一次啟動時，請在 Copilot CLI 裡輸入 /login，依畫面指示登入你的 GitHub 帳號。' -ForegroundColor Yellow
exit 0
