# 購物網站示範（GitHub Copilot 工作坊：Spec Kit 起始專案）

> [!IMPORTANT]
> **開始之前，請先執行環境準備腳本**：以「系統管理員」身分開啟 PowerShell，在 repo 根目錄執行：
>
> ```powershell
> powershell -ExecutionPolicy Bypass -File docs\lab-env-prepare.ps1
> ```
>
> 此腳本與第一段 Python repo（copilot-workshop-command）相同，一次裝好整天課程所需環境。腳本會用 winget 安裝 Git、.NET 10 SDK、Node.js LTS、Python 3.13、PowerShell 7、uv、VS Code Insiders 與 GitHub Copilot CLI，並用 uv 安裝 Specify CLI（`specify-cli` 1.4.8）（已安裝的會略過；教室電腦已預裝 SQL Server，不需要 Docker）。完成後重新開啟終端機，執行 `specify version` 確認，再執行 `copilot` 並輸入 `/login` 登入 GitHub。
>
> 接著在 repo 根目錄執行一次 `specify init --here --force --integration copilot --script ps`（講師會先 Live Demo，之後換你自己做），做完用 `git checkout` 還原自訂檔，細節見下方「如何開始（學員）」第 2 步。

ASP.NET Core MVC + SQL Server 的購物網站範例，用來示範 **GitHub Spec Kit 的規格驅動開發（Spec-Driven Development, SDD）**：
用一連串指令（`/speckit-constitution` → `/speckit-specify` → … → `/speckit-implement`）讓 Copilot 一步步產生原則、規格、計畫與任務，再依任務實作。
每一步都會在 repo 裡多出看得見的檔案，所以隨時知道自己做到哪裡。

## 分支說明（先看這段）

| 分支 | 用途 | 內容 |
|---|---|---|
| **`main`／`start`**（目前這個） | **乾淨的起始專案**，學員從這裡開始 | Spec Kit 設定（`.specify/`、`.github/`）、constitution、UI 範本、文件；`src/ShoppingDemo/` 只有**空的 MVC 骨架**（可 build、可執行，沒有任何購物功能、沒有資料庫），**沒有 `specs/`** |
| **`demo-complete`** | **完成版的參考實作**（課堂示範、做不出來時對照） | 完整的購物網站（`specs/001-shopping-site/` 規格 + `src/ShoppingDemo/` 實作），前後台都已套用 Material Dashboard PRO |

> 想看完成版：`git switch demo-complete`（或在 GitHub 切到該分支）。`main` 與 `start` 內容相同。
> 前端 UI 一律使用 Material Dashboard PRO（`docs/frontend-template/`，constitution 原則 VII 規定，且不得另引其他 UI 框架）。

## 取得專案

```bash
git clone https://github.com/jeff1121/copilot-workshop-shopping-demo.git
cd copilot-workshop-shopping-demo
```

這個 repo 是 **private**，需要先被邀請為 collaborator 才能 clone：

1. 課前把你的 GitHub 帳號告訴講師，講師會把你加成 collaborator。
2. 到 Email 或 <https://github.com/notifications> 按 **Accept invitation** 接受邀請。
3. 第一次 `git clone` 時，Windows 的 Git 會跳出 **Git Credential Manager** 視窗，選 **Sign in with your browser**，用同一個 GitHub 帳號登入並授權，之後就會記住。
4. 出現 `Repository not found` 或 `403`：代表還沒接受邀請，或登入的是別的帳號。到「認證管理員 → Windows 認證」刪除 `git:https://github.com` 後再 clone 一次。

GitHub 位置：<https://github.com/jeff1121/copilot-workshop-shopping-demo>

- **工作坊講義**：[`docs/lecture/day1-12-08-講義與講稿.md`](docs/lecture/day1-12-08-講義與講稿.md)（第一場 12/8 的時間表、講稿、示範步驟與提示詞）
- **Spec Kit 逐步導覽**：[`docs/speckit-walkthrough.md`](docs/speckit-walkthrough.md)（每一步的指令、產出、檢查清單與進度清單）
- **SDD 實作步驟**：[`docs/SDD_SHOPPING_SITE_STEPS.md`](docs/SDD_SHOPPING_SITE_STEPS.md)（每一步的 /指令與要貼入的描述）

## 專案結構（main／start）

```text
.
├── README.md
├── .config/dotnet-tools.json         # dotnet-ef 10.0.15（local tool，實作資料庫時使用）
├── .env.example                      # SQL Server 密碼範例（備案：自己電腦改用 Docker 時複製成 .env）
├── docker-compose.yml                # SQL Server 2022（備案：自己電腦沒有本機 SQL Server 時）
├── docs/frontend-template/
│   └── material-dashboard-pro/       # UI 範本（Material Dashboard PRO v3.1.0）：assets/ 與參考頁 pages/；網站以 /mdp/ 提供
├── .github/
│   ├── copilot-instructions.md       # Copilot 每次對話自動載入的精簡規範（與 constitution 一致）
│   └── skills/speckit-*/             # Spec Kit 的 Copilot 指令（/speckit-specify 等，由 specify init 產生）
├── .specify/                         # Spec Kit 本體（由 specify init 產生）
│   ├── memory/constitution.md        # 專案原則（Constitution）
│   ├── templates/                    # spec、plan、tasks、checklist 範本
│   ├── scripts/bash/                 # 指令用的輔助腳本（sh 版）；Windows 執行 specify init --script ps 後會多出 scripts/powershell/（ps1 版）
│   └── workflows/、integration.json … # Spec Kit 設定
├── docs/
│   ├── SDD_SHOPPING_SITE_STEPS.md    # SDD 實作步驟：/指令與要貼入的描述
│   ├── speckit-walkthrough.md        # Spec Kit 逐步導覽（繁中）
│   ├── speckit-progress.py           # 進度檢查工具（只讀）
│   └── lecture/day1-12-08-講義與講稿.md
└── src/ShoppingDemo/                 # 空的 ASP.NET Core MVC 骨架（net10.0）
    ├── Program.cs                    # 已把範本 assets 對應到 /mdp/；沒有資料庫、沒有 Session
    ├── Controllers/HomeController.cs # 只有 Index 與 Error
    ├── Views/                        # _Layout（只引用 /mdp CSS／JS）、Home/Index、Error
    └── wwwroot/                      # jQuery 與 jQuery Validation（僅供表單驗證）、site.css、site.js
```

骨架**刻意沒有**任何 NuGet 套件、Model、DbContext、Migration 與購物功能；這些由你用 Spec Kit 產生（資料庫套件請依 constitution：EF Core 10.0.15、SQL Server）。

## 需要安裝

> Windows 學員請先以系統管理員身分在 repo 根目錄執行 `powershell -ExecutionPolicy Bypass -File docs\lab-env-prepare.ps1`（腳本：[`docs/lab-env-prepare.ps1`](docs/lab-env-prepare.ps1)），用 winget 一次安裝 Git、.NET 10 SDK、Node.js LTS、Python 3.13、PowerShell 7、uv、VS Code Insiders 與 GitHub Copilot CLI，並用 uv 安裝 Specify CLI（`specify-cli` 1.4.8）（已安裝會略過）。

**執行網站**

- **.NET SDK 10.0**（開發時使用 10.0.404）
- **SQL Server 2019 以上**：教室電腦已預裝 SQL Server（Windows 原生版），**不需要 Docker**（教室電腦有硬碟還原，無法安裝需要 Hyper-V 與重開機的 Docker Desktop）。自己的電腦可另用 Docker Desktop（映像檔 `mcr.microsoft.com/mssql/server:2022-latest`）
- **VS Code Insiders**（Copilot 內建，用 GitHub 帳號登入即可；需要 Copilot 授權；使用 Agent 模式），再加裝 **C# Dev Kit**

**使用 Spec Kit**（第一場工作坊第 4 段）

- **Python 3.11+** 與 [**uv**](https://docs.astral.sh/uv/)（環境準備腳本已安裝）
- **Specify CLI**：環境準備腳本會執行 `uv tool install specify-cli==1.4.8`（本工作坊驗證的版本）。完整安裝、釘選版本與 `specify check` 見下方「如何開始（學員）」。
- 本 repo 已用 `specify init --here --integration copilot` 初始化過（腳本類型是 `sh`，需要 bash）。**Windows 學員要在 repo 根目錄再執行一次** `specify init --here --force --integration copilot --script ps`，把 Spec Kit 的腳本換成 PowerShell 版，之後**不需要 Git Bash**（Git 仍要保留，用來 clone）。步驟與還原方式見「如何開始（學員）」第 2 步。

## 如何執行

**起始骨架**（不需要資料庫）：

```bash
cd src/ShoppingDemo
dotnet run --launch-profile http     # 開啟 http://localhost:5259 ，會看到「起始專案」頁
```

**完成版**（`demo-complete` 分支，需要 SQL Server）：

教室與已安裝 SQL Server 的電腦，請先確認 **SQL Server 服務已啟動**，再修改連線字串並建立資料庫：

```bash
git switch demo-complete
# 編輯 src/ShoppingDemo/appsettings.json 的連線字串（依教室電腦實際設定調整），例如：
# Server=localhost;Database=ShoppingDemoDb;Trusted_Connection=True;TrustServerCertificate=True
# Express 版：Server=localhost\SQLEXPRESS;Database=ShoppingDemoDb;Trusted_Connection=True;TrustServerCertificate=True
dotnet tool restore
cd src/ShoppingDemo
dotnet tool run dotnet-ef database update
dotnet run --launch-profile http     # 前台：/、/Products、/Cart、/Orders；後台：/Admin/Products
```

`appsettings.json` 裡現有的連線字串是 Docker 備案用的範例（`localhost,1433` + `sa`），課堂上請改成本機設定。repo 內的密碼只是**範例佔位字串**，請勿把真實密碼提交進版本控制。

**自己電腦沒有 SQL Server 時**（備案，教室電腦請不要用）：

```bash
cp .env.example .env          # 編輯 .env，把 MSSQL_SA_PASSWORD 改成你自己的密碼
docker compose up -d
# 把 src/ShoppingDemo/appsettings.json 連線字串裡的 Password 改成同一組密碼
# （預設為 Server=localhost,1433;Database=ShoppingDemoDb;User Id=sa;Password=...;TrustServerCertificate=True）
dotnet tool restore
cd src/ShoppingDemo
dotnet tool run dotnet-ef database update
dotnet run --launch-profile http
```

`.env` 已被 `.gitignore` 排除，請勿提交。

**部署**：`dotnet publish` 會把範本 `assets/` 一併複製到發佈目錄的 `mdp-assets/`；`Program.cs` 會先找這個目錄，找不到再往上找原始碼樹的 `docs/frontend-template/`。不必再手動複製，發佈後一樣用 `/mdp/...` 引用。

## 如何開始（學員）

這份是給學員的逐步指引。請先完成上方「需要安裝」，再依序做下面三步（第 2 步是 Windows 學員在課堂上自己做的 `specify init`）。本 repo 的 constitution 已寫好，課堂上通常從 `/speckit-specify` 開始即可（想重走原則再下 `/speckit-constitution`）。

### 1. 確認 Specify CLI 已安裝

環境準備腳本（`docs\lab-env-prepare.ps1`）已經用 winget 安裝 [**uv**](https://docs.astral.sh/uv/)，並執行 `uv tool install specify-cli==1.4.8`。**重新開啟終端機**後確認（2026-12-07 已在 Windows 實測）：

```powershell
uv --version
specify version    # 應顯示 CLI Version 1.4.8
specify check      # 檢查必要工具是否已安裝（離線掃描環境，不會升級套件）
```

找不到 `specify`（腳本沒裝成，或用自己的電腦）時，手動安裝；需要 **Python 3.11+** 與 uv。Specify CLI（套件名稱 `specify-cli`）有兩條官方安裝途徑，效果相同（依 [官方 README](https://github.com/github/spec-kit) 與 [安裝說明](https://github.github.io/spec-kit/installation.html)）：

```bash
# 途徑 A：從 PyPI 安裝並釘選 1.4.8（本 repo 腳本使用的寫法）
uv tool install specify-cli==1.4.8

# 途徑 B：從 GitHub 原始碼安裝並釘選發行版（官方建議用來固定版本；注意 tag 要保留開頭的 v）
uv tool install specify-cli --from git+https://github.com/github/spec-kit.git@v1.4.8
```

裝完若仍找不到 `specify`，執行 `uv tool update-shell` 並重新開啟終端機。若只想知道有沒有更新的發行版，用 `specify self check`（唯讀，不會改動安裝）。

### 2. 在 repo 根目錄執行 `specify init`

本 repo 已用 `specify init --here --integration copilot` 初始化過，但當時腳本類型是 `sh`（bash）。**Windows 學員要用 `--script ps` 再執行一次**，Spec Kit 的指令（`/speckit-*`）就會改呼叫 `.specify/scripts/powershell/*.ps1`，不需要 Git Bash。上課時講師會先在投影幕 Live Demo，之後留時間讓你自己做。

在 **repo 根目錄**（PowerShell）依序：

```powershell
# 1) 先確認工作目錄是乾淨的（沒有未提交的變更）
git status

# 2) 初始化（官方安裝頁寫法；--force 略過「目錄不是空的」確認）
specify init --here --force --integration copilot --script ps

# 3) 看 init 改了哪些檔案
git status

# 4) 還原我們自己改好的檔案（constitution、copilot-instructions、範本）
git checkout -- .specify/memory/constitution.md .github/copilot-instructions.md .specify/templates
git status
```

**實測結果（Windows，Spec Kit 1.4.8，2026-12-07，GitHub Actions `windows-2022`）：**

- **不會被覆蓋**：`.specify/memory/constitution.md`（版本仍是 1.2.2，畫面會顯示 `Constitution setup (existing file preserved)`）、`.github/copilot-instructions.md`、`specs/`、`src/`。
- **會被覆蓋，需要還原**：`.specify/templates/`。init 會用預設範本蓋掉我們在 `plan-template.md`、`tasks-template.md` 加的 UI 範本（原則 VII）提示；所以第 4 步要 `git checkout` 還原。（即使沒還原，constitution 本身的原則 VII 仍然有效，只是範本少了提醒。）
- **會被改，需要保留**：`.github/skills/speckit-*/SKILL.md`（改成呼叫 `.specify/scripts/powershell/*.ps1`）、`.specify/init-options.json` 與 `integration.json`（`script` 改成 `ps`）、`.specify/integrations/*.manifest.json`，以及新增的 `.specify/scripts/powershell/`。這些就是換成 PowerShell 版的結果，請留著。
- 在 Windows 上可能還會看到 `.specify/.gitignore` 顯示為已修改，只是換行字元（LF／CRLF）不同，可以忽略。
- 這些變更**不需要提交**；也不要把 `git checkout` 的範圍擴大到 `.github/skills/` 或 `.specify/scripts/`，否則會退回 bash 版。

做完後可以快速確認：`.specify/scripts/powershell/` 有 7 個檔案，`.specify/init-options.json` 的 `"script"` 是 `"ps"`。

> macOS／Linux 的 repo 內建 `sh` 腳本就能直接用，不需要加 `--script ps`，也不必重新 init。若你要在別的空目錄從零建立新專案：`specify init <專案名稱> --integration copilot`（Windows 加 `--script ps`）。

### 3. 回到 VS Code，用 Copilot Agent 逐步執行 skills

在 repo 根目錄打開 VS Code：

```bash
code .
```

1. 確認已登入 **GitHub Copilot**，打開 **Copilot Chat**，切到 **Agent 模式**。這些指令要打在 Chat，**不是終端機**。
2. 官方文件常寫成 `/speckit.specify`（有點）；**GitHub Copilot 預設使用 skills，實際輸入是連字號** `/speckit-specify`。沒反應再試有點的寫法。
3. 本 repo 的 constitution 已存在，可先打開 `.specify/memory/constitution.md` 讀過。若要走完整流程，再依序下指令。**一次只下一個**，先檢查產出沒問題，再進下一步：

   `/speckit-constitution` → `/speckit-specify` →（建議）`/speckit-clarify` → `/speckit-plan` → `/speckit-tasks` →（建議）`/speckit-analyze` → `/speckit-implement` → `/speckit-converge`

   括號中的 `clarify`、`analyze` 是選擇性但強烈建議；`implement` 之後用 `converge` 收斂，若還有追加任務就再回到 `implement`。
4. 任何時候在 repo 根目錄看進度：

```bash
python3 docs/speckit-progress.py     # macOS / Linux，或已把 python3 加到 PATH 的環境
py docs/speckit-progress.py          # Windows（Python 啟動器）
```

逐步提示詞可直接從 [`docs/SDD_SHOPPING_SITE_STEPS.md`](docs/SDD_SHOPPING_SITE_STEPS.md) 複製修改；每一步會產生什麼、要檢查什麼，見 [`docs/speckit-walkthrough.md`](docs/speckit-walkthrough.md)。做不出來或想對照時，切到 `demo-complete` 看完成版的規格（`specs/001-shopping-site/`）與程式，不要直接把完成品複製過來當自己的作業。

## 備註

- **UI 圖示**：請用 Material Symbols Rounded（Google Fonts，需要網路）。本份範本的 Nucleo 字型檔（`docs/frontend-template/material-dashboard-pro/assets/fonts/nucleo*`）已損壞，不要引用。詳見 constitution 原則 VII。
- 依 constitution 1.2.2，允許建立測試專案：核心 Services 寫單元測試，另用 Playwright 寫一條端對端主流程；覆蓋率 100% 與 TDD 為課後挑戰（`main`／`start` 起始專案尚未包含測試，會在 SDD 流程中建立）。示範專案仍不做登入與權限。
- 完成版（`demo-complete`）的製作者以 SQLite 的拋棄式副本跑過主要頁面流程，但**尚未實際連接 SQL Server 執行**；請在上課前用上面的步驟完整跑一次。
