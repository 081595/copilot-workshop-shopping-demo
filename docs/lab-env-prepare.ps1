# lab-env-prepare.ps1
# 用途：準備 GitHub Copilot 工作坊的 Lab 環境（僅適用 Windows）。
#   1. 用 winget 安裝最新版 VS Code Insiders（套件 ID：Microsoft.VisualStudioCode.Insiders）
#   2. 用 winget 安裝 GitHub Copilot CLI（套件 ID：GitHub.Copilot）
# 已安裝的項目會略過；任何步驟失敗時以非 0 結束碼結束。
# 執行方式：在 PowerShell 執行 `powershell -ExecutionPolicy Bypass -File docs\lab-env-prepare.ps1`

$ErrorActionPreference = 'Stop'

function Write-Step($msg) { Write-Host "==> $msg" -ForegroundColor Cyan }
function Write-Ok($msg)   { Write-Host "    $msg" -ForegroundColor Green }
function Fail($msg)       { Write-Host "錯誤：$msg" -ForegroundColor Red; exit 1 }

# 檢查 winget
Write-Step '檢查 winget 是否可用'
if (-not (Get-Command winget -ErrorAction SilentlyContinue)) {
    Fail '找不到 winget，請先從 Microsoft Store 安裝或更新「應用程式安裝程式（App Installer）」。'
}
Write-Ok 'winget 可用'

# 判斷 winget 套件是否已安裝
function Test-WingetInstalled($id) {
    winget list --id $id --exact --accept-source-agreements *> $null
    return ($LASTEXITCODE -eq 0)
}

# 安裝 winget 套件（已安裝則略過）
function Install-WingetPackage($id, $name) {
    Write-Step "安裝 $name"
    if (Test-WingetInstalled $id) {
        Write-Ok "$name 已安裝，略過"
        return
    }
    winget install --id $id --exact --silent --accept-package-agreements --accept-source-agreements
    if ($LASTEXITCODE -ne 0) { Fail "$name 安裝失敗（winget 結束碼 $LASTEXITCODE）" }
    Write-Ok "$name 安裝完成"
}

Install-WingetPackage 'Microsoft.VisualStudioCode.Insiders' 'VS Code Insiders'
Install-WingetPackage 'GitHub.Copilot' 'GitHub Copilot CLI'

Write-Host ''
Write-Host '全部完成！請重新開啟終端機，再執行 `copilot` 啟動 Copilot CLI。' -ForegroundColor Green
Write-Host '第一次啟動時，請在 Copilot CLI 裡輸入 /login，依畫面指示登入你的 GitHub 帳號。' -ForegroundColor Yellow
exit 0
