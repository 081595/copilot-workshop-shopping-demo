# 購物網站示範（GitHub Copilot 工作坊：Spec Kit 起始專案）

ASP.NET Core MVC + SQL Server 的購物網站範例，用來示範 **GitHub Spec Kit 的規格驅動開發（Spec-Driven Development, SDD）**：
用一連串指令（`/speckit-constitution` → `/speckit-specify` → … → `/speckit-implement`）讓 Copilot 一步步產生原則、規格、計畫與任務，再依任務實作。
每一步都會在 repo 裡多出看得見的檔案，所以隨時知道自己做到哪裡。

## 分支說明（先看這段）

| 分支 | 用途 | 內容 |
|---|---|---|
| **`main`／`start`**（目前這個） | **乾淨的起始專案**，學員從這裡開始 | Spec Kit 設定（`.specify/`、`.github/`）、constitution、UI 範本、文件；`src/ShoppingDemo/` 只有**空的 MVC 骨架**（可 build、可執行，沒有任何購物功能、沒有資料庫），**沒有 `specs/`** |
| **`demo-complete`** | **完成版的參考實作**（課堂示範、做不出來時對照） | 完整的購物網站（`specs/001-shopping-site/` 規格 + `src/ShoppingDemo/` 實作），前後台都已套用 Material Dashboard PRO |

> 想看完成版：`git switch demo-complete`（或在 GitHub 切到該分支）。`main` 與 `start` 內容相同。
> 前端 UI 一律使用 Material Dashboard PRO（`frontend-template/`，constitution 原則 VII 規定，且不得另引其他 UI 框架）。

## 取得專案

```bash
git clone https://github.com/jeff1121/copilot-workshop-shopping-demo.git
cd copilot-workshop-shopping-demo
```

這個 repo 是 **private**，需要先被邀請為 collaborator 才能 clone。

GitHub 位置：<https://github.com/jeff1121/copilot-workshop-shopping-demo>

- **工作坊講義**：[`docs/lecture/day1-12-08-講義與講稿.md`](docs/lecture/day1-12-08-講義與講稿.md)（第一場 12/8 的時間表、講稿、示範步驟與提示詞）
- **Spec Kit 逐步導覽**：[`docs/speckit-walkthrough.md`](docs/speckit-walkthrough.md)（每一步的指令、產出、檢查清單與進度清單）
- **Spec Kit 提示詞範本**：[`docs/SPEC_KIT_GUIDE.md`](docs/SPEC_KIT_GUIDE.md)（沒想法時可直接複製修改，逐步說明能提供哪些網購系統資訊）

## 專案結構（main／start）

```text
.
├── README.md
├── .config/dotnet-tools.json         # dotnet-ef 10.0.15（local tool，實作資料庫時使用）
├── .env.example                      # SQL Server 密碼範例（複製成 .env）
├── docker-compose.yml                # SQL Server 2022（實作到資料庫時才需要）
├── frontend-template/
│   └── material-dashboard-pro/       # UI 範本（Material Dashboard PRO v3.1.0）：assets/ 與參考頁 pages/；網站以 /mdp/ 提供
├── .github/
│   ├── copilot-instructions.md       # Copilot 每次對話自動載入的精簡規範（與 constitution 一致）
│   └── skills/speckit-*/             # Spec Kit 的 Copilot 指令（/speckit-specify 等，由 specify init 產生）
├── .specify/                         # Spec Kit 本體（由 specify init 產生）
│   ├── memory/constitution.md        # 專案原則（Constitution）
│   ├── templates/                    # spec、plan、tasks、checklist 範本
│   ├── scripts/bash/                 # 指令用的輔助腳本
│   └── workflows/、integration.json … # Spec Kit 設定
├── docs/
│   ├── SPEC_KIT_GUIDE.md             # 學員可複製修改的逐步提示詞範本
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

**執行網站**

- **.NET SDK 10.0**（開發時使用 10.0.404）
- **Docker Desktop**，映像檔 `mcr.microsoft.com/mssql/server:2022-latest`；或自備 **SQL Server 2019 以上**
- **VS Code**，安裝 **C# Dev Kit** 與 **GitHub Copilot**（需要 Copilot 授權；使用 Agent 模式）

**使用 Spec Kit**（第一場工作坊第 4 段）

- **Python 3.11+** 與 [**uv**](https://docs.astral.sh/uv/)
- 安裝 Specify CLI：`uv tool install specify-cli`（開發時驗證的版本：1.4.8）
- 本 repo **已經初始化過 Spec Kit**（`specify init --here --integration copilot`），所以不必再執行 `specify init`，clone 後直接在 Copilot Chat 輸入 `/speckit-…` 即可。CLI 主要用於從零建立新專案、升級，以及 **Windows 沒有 bash 時**切換成 PowerShell 腳本：

```bash
specify init --here --force --integration copilot --script ps   # 不會覆蓋既有的 constitution 與 specs；產生的變更不要提交
```

> 指令寫法：官方文件寫成 `/speckit.specify`，**GitHub Copilot 預設使用的是連字號 `/speckit-specify`**。指令要輸入在 **Copilot Chat（Agent 模式）**，不是終端機。

## 如何執行

**起始骨架**（不需要資料庫）：

```bash
cd src/ShoppingDemo
dotnet run --launch-profile http     # 開啟 http://localhost:5259 ，會看到「起始專案」頁
```

**完成版**（`demo-complete` 分支，需要 SQL Server）：

```bash
git switch demo-complete
cp .env.example .env          # 編輯 .env，把 MSSQL_SA_PASSWORD 改成你自己的密碼
docker compose up -d
# 把 src/ShoppingDemo/appsettings.json 連線字串裡的 Password 改成同一組密碼
dotnet tool restore
cd src/ShoppingDemo
dotnet tool run dotnet-ef database update
dotnet run --launch-profile http     # 前台：/、/Products、/Cart、/Orders；後台：/Admin/Products
```

檔案中的 SA 密碼只是**範例佔位字串**，請改成你自己的；`.env` 已被 `.gitignore` 排除，請勿提交。

**部署**：`dotnet publish` 會把範本 `assets/` 一併複製到發佈目錄的 `mdp-assets/`；`Program.cs` 會先找這個目錄，找不到再往上找原始碼樹的 `frontend-template/`。不必再手動複製，發佈後一樣用 `/mdp/...` 引用。

## 如何開始（學員）

1. 先執行 `python docs/speckit-progress.py` 看目前走到哪一步。
2. 打開 [`docs/SPEC_KIT_GUIDE.md`](docs/SPEC_KIT_GUIDE.md)，依步驟複製提示詞到 Copilot Chat（Agent 模式），一次一個指令：`/speckit-specify` → `/speckit-clarify` → `/speckit-plan` → `/speckit-tasks` → `/speckit-analyze` → `/speckit-implement` → `/speckit-converge`（`constitution` 已有，可直接檢視 `.specify/memory/constitution.md`）。
3. 每一步的產出與檢查重點見 [`docs/speckit-walkthrough.md`](docs/speckit-walkthrough.md)。
4. 做不出來或想對照時，切到 `demo-complete` 看完成版的規格（`specs/001-shopping-site/`）與程式。

## 備註

- **UI 圖示**：請用 Material Symbols Rounded（Google Fonts，需要網路）。本份範本的 Nucleo 字型檔（`frontend-template/material-dashboard-pro/assets/fonts/nucleo*`）已損壞，不要引用。詳見 constitution 原則 VII。
- `main`／`start` 沒有單元測試專案，也沒有登入與權限（示範用途）。
- 完成版（`demo-complete`）的製作者以 SQLite 的拋棄式副本跑過主要頁面流程，但**尚未實際連接 SQL Server 執行**；請在上課前用上面的步驟完整跑一次。
