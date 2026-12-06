# 購物網站示範（GitHub Copilot 工作坊：Spec Kit 完成版參考實作）

ASP.NET Core MVC + SQL Server 的購物網站範例，用來示範 **GitHub Spec Kit 的規格驅動開發（Spec-Driven Development, SDD）**：
用一連串指令（`/speckit-constitution` → `/speckit-specify` → … → `/speckit-implement`）讓 Copilot 一步步產生原則、規格、計畫與任務，再依任務實作。
每一步都會在 repo 裡多出看得見的檔案，所以隨時知道自己做到哪裡。

> 功能：商品列表／詳情、後台商品管理、購物車、免註冊結帳、訂單列表／詳情。介面為繁體中文，沒有登入機制，UI 範本為 Material Dashboard PRO（`frontend-template/`，constitution 原則 VII 規定前端必須使用，且不得另引其他 UI 框架）；**前後台所有畫面都已套用這套範本**（sidenav + navbar 版面、card、table、badge、表單元件，已移除預設 Bootstrap）。

## 分支說明（先看這段）

| 分支 | 用途 | 內容 |
|---|---|---|
| **`demo-complete`**（目前這個） | **完成版的參考實作**（課堂示範、做不出來時對照） | 完整的購物網站：`specs/001-shopping-site/` 規格 + `src/ShoppingDemo/` 實作，已套用 Material Dashboard PRO |
| **`main`／`start`** | **乾淨的起始專案**，學員從這裡開始 | Spec Kit 設定、constitution、UI 範本與文件；`src/ShoppingDemo/` 只有空的 MVC 骨架，沒有 `specs/` |

> 這個 repo 是 **private**，需要先被邀請為 collaborator 才能 clone。學員請從 `main`（或 `start`）開始，`demo-complete` 只用來對照。

## 取得專案

```bash
git clone https://github.com/jeff1121/copilot-workshop-shopping-demo.git
cd copilot-workshop-shopping-demo
git switch demo-complete     # 完成版；乾淨的起始專案是 main／start
```

GitHub 位置：<https://github.com/jeff1121/copilot-workshop-shopping-demo>

- **工作坊講義**：[`docs/lecture/day1-12-08-講義與講稿.md`](docs/lecture/day1-12-08-講義與講稿.md)（第一場 12/8 的時間表、講稿、示範步驟與提示詞）
- **Spec Kit 逐步導覽**：[`docs/speckit-walkthrough.md`](docs/speckit-walkthrough.md)（每一步的指令、產出、檢查清單與進度清單）
- **Spec Kit 提示詞範本**：[`docs/SPEC_KIT_GUIDE.md`](docs/SPEC_KIT_GUIDE.md)（沒想法時可直接複製修改，逐步說明能提供哪些網購系統資訊）

## 專案結構

```text
.
├── README.md
├── .config/dotnet-tools.json         # dotnet-ef 10.0.15（local tool）
├── .env.example                      # SQL Server 密碼範例（複製成 .env）
├── docker-compose.yml                # SQL Server 2022
├── frontend-template/
│   └── material-dashboard-pro/       # UI 範本（Material Dashboard PRO v3.1.0）：assets/ 與參考頁 pages/；網站以 /mdp/ 提供（_Layout 與所有畫面已套用）
├── .github/
│   ├── copilot-instructions.md       # Copilot 每次對話自動載入的精簡規範（與 constitution 一致）
│   └── skills/speckit-*/             # Spec Kit 的 Copilot 指令（/speckit-specify 等，由 specify init 產生）
├── .specify/                         # Spec Kit 本體（由 specify init 產生）
│   ├── memory/constitution.md        # 專案原則（Constitution）
│   ├── templates/                    # spec、plan、tasks、checklist 範本
│   ├── scripts/bash/                 # 指令用的輔助腳本
│   └── workflows/、integration.json … # Spec Kit 設定
├── specs/
│   └── 001-shopping-site/            # 購物網站的完整規格（Spec Kit 產出物）
│       ├── spec.md                   # 使用者故事、Acceptance Scenarios、需求、Clarifications
│       ├── plan.md                   # 技術背景、Constitution Check、專案結構
│       ├── research.md               # 技術決策（Decision / Rationale / Alternatives）
│       ├── data-model.md             # 實體與關聯（含 mermaid ER 圖）
│       ├── quickstart.md             # 可執行的驗證步驟
│       ├── contracts/routes.md       # HTTP 路由與表單契約
│       ├── checklists/requirements.md# 規格品質檢查表
│       └── tasks.md                  # 分階段任務（含 [P] 平行標記、已勾選）
├── docs/
│   ├── SPEC_KIT_GUIDE.md             # 學員可複製修改的逐步提示詞範本
│   ├── speckit-walkthrough.md        # Spec Kit 逐步導覽（繁中）
│   ├── speckit-progress.py           # 進度檢查工具（只讀）
│   └── lecture/day1-12-08-講義與講稿.md
└── src/ShoppingDemo/
    ├── Models/                       # Product、Cart、CartItem、Order、OrderItem
    ├── Data/AppDbContext.cs          # 關聯設定與種子資料
    ├── Migrations/
    ├── Services/                     # CartService、OrderService（商業規則）
    ├── Controllers/                  # Home、Products、Cart、Orders
    ├── Areas/Admin/                  # 後台商品管理（/Admin/Products）
    ├── ViewComponents/               # 導覽列購物車徽章
    └── Views/                        # 已套用 Material Dashboard PRO：Shared/_Layout（sidenav + navbar）與各頁
```

## 需要安裝

**執行網站**

- **.NET SDK 10.0**（開發時使用 10.0.404）
- **Docker Desktop**，映像檔 `mcr.microsoft.com/mssql/server:2022-latest`；或自備 **SQL Server 2019 以上**
- **VS Code**，安裝 **C# Dev Kit** 與 **GitHub Copilot**（需要 Copilot 授權；使用 Agent 模式）

**使用 Spec Kit**（第一場工作坊第 4 段）

- **Python 3.11+** 與 [**uv**](https://docs.astral.sh/uv/)
- 安裝 Specify CLI：`uv tool install specify-cli`（官方 PyPI 寫法，2026-12 仍然有效；本工作坊驗證的版本是 1.4.8）。完整安裝、釘選版本與 `specify check` 見下方「如何開始（學員）」。
- 本 repo **已經初始化過 Spec Kit**（`specify init --here --integration copilot`），不必再對這個目錄執行 `specify init`。clone 後依「如何開始（學員）」在 Copilot Chat 輸入 `/speckit-…` 即可。

## 如何執行

```bash
# 1. 建立 .env 並修改密碼（使用 Docker 時），然後啟動 SQL Server
cp .env.example .env          # 編輯 .env，把 MSSQL_SA_PASSWORD 改成你自己的密碼
docker compose up -d

# 2. 把 src/ShoppingDemo/appsettings.json 連線字串裡的 Password 改成同一組密碼
#    （或改用 user-secrets：dotnet user-secrets set "ConnectionStrings:DefaultConnection" "..."）
#    自備 SQL Server 的話，直接改這個連線字串即可

# 3. 還原工具、建立資料庫與種子資料
dotnet tool restore
cd src/ShoppingDemo
dotnet tool run dotnet-ef database update

# 4. 執行
dotnet run --launch-profile http     # 開啟 http://localhost:5259
```

- 前台：`/`、`/Products`、`/Cart`、`/Orders`；後台：`/Admin/Products`
- 檔案中的 SA 密碼只是**範例佔位字串**，請改成你自己的；`.env` 已被 `.gitignore` 排除，請勿提交。
- 逐項驗證步驟見 [`specs/001-shopping-site/quickstart.md`](specs/001-shopping-site/quickstart.md)。
- **部署**：`dotnet publish` 會把範本 `assets/` 一併複製到發佈目錄的 `mdp-assets/`；`Program.cs` 會先找這個目錄，找不到再往上找原始碼樹的 `frontend-template/`。不必再手動複製，發佈後一樣用 `/mdp/...` 引用。

## 如何開始（學員）

**這個分支是完成版的參考實作**，用來對照規格與已套用 Material Dashboard PRO 的程式。若要從乾淨的起始專案自己走一遍 Spec Kit，請先 `git switch start`（或 `main`，內容相同），再依下面步驟進行；不要直接把這個分支的 `specs/` 或 `src/` 複製過去當作業。

請先完成上方「需要安裝」，再依序做下面三步。

### 1. 安裝 Specify CLI 並確認環境

需要 **Python 3.11+** 與 [**uv**](https://docs.astral.sh/uv/)。Specify CLI（套件名稱 `specify-cli`）有兩條官方安裝途徑，效果相同（2026-12-06 依 [官方 README](https://github.com/github/spec-kit) 與 [安裝說明](https://github.github.io/spec-kit/installation.html) 驗證；PyPI 當時最新版也是 1.4.8）：

```bash
# 途徑 A：從 PyPI 安裝（官方「Get started」寫法，目前有效，會裝到 PyPI 最新版）
uv tool install specify-cli

# 途徑 B：從 GitHub 原始碼安裝並釘選發行版（官方建議用來固定版本；注意 tag 要保留開頭的 v）
uv tool install specify-cli --from git+https://github.com/github/spec-kit.git@v1.4.8
```

兩種都是官方維護的安裝方式，課堂建議用途徑 B 釘選 1.4.8，與本 repo 驗證過的版本一致。裝好後在**終端機**確認：

```bash
specify version    # 應顯示 CLI Version 1.4.8（或你釘選的版本）
specify check      # 檢查必要工具是否已安裝（離線掃描環境，不會升級套件）
```

若只想知道有沒有更新的發行版，用 `specify self check`（唯讀，不會改動安裝）。

### 2. 這個 repo 不必再執行 `specify init`

本 repo **已經初始化過 Spec Kit**（當時使用 `specify init --here --integration copilot`），`.specify/` 與 `.github/skills/` 都在，clone 下來後直接進下一步即可。**不要再對這個目錄執行 `specify init`**，以免覆蓋 constitution 或產生不該提交的變更。

若你要在別的空目錄從零建立一個新專案，才需要 `specify init`。1.4.8 的寫法是：

```bash
specify init <專案名稱> --integration copilot
cd <專案名稱>
```

- `--integration copilot`：安裝 GitHub Copilot 的 skills（`/speckit-…`）。
- 初始化「目前這個目錄」可用 `specify init --here --integration copilot`，或 `specify init . --integration copilot`。
- Windows 沒有 bash 時，加上 `--script ps` 產生 PowerShell 腳本。若必須在本 repo 切換腳本，用 `specify init --here --force --integration copilot --script ps`（`--force` 略過「目錄不是空的」確認）；產生的變更不要提交。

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

逐步提示詞可直接從 [`docs/SPEC_KIT_GUIDE.md`](docs/SPEC_KIT_GUIDE.md) 複製修改；每一步會產生什麼、要檢查什麼，見 [`docs/speckit-walkthrough.md`](docs/speckit-walkthrough.md)。

## 如何閱讀 Spec Kit 的產出（建議順序）

先執行 `python docs/speckit-progress.py` 看整體進度，然後依序閱讀：

1. `.specify/memory/constitution.md`：專案原則（所有後續步驟都以它為準）
2. `specs/001-shopping-site/spec.md`：**做什麼、為什麼**——使用者故事、Given/When/Then、需求、Clarifications
3. `plan.md`、`research.md`：**怎麼做**——技術背景、Constitution Check、決策與替代方案
4. `data-model.md`、`contracts/routes.md`：資料模型（含 ER 圖）與對外路由
5. `tasks.md`：任務清單，分階段、可平行（`[P]`）、每項連回檔案與使用者故事
6. `src/ShoppingDemo/`：依任務實作出來的程式碼
7. `docs/speckit-walkthrough.md`：每一步實際輸入的指令、Copilot 產生什麼、移到下一步前要檢查什麼
8. `docs/SPEC_KIT_GUIDE.md`：沒想法時可直接複製修改的逐步提示詞（每個步驟能提供哪些網購系統資訊）

> `specs/001-shopping-site/` 是依 Spec Kit 實際安裝的範本與指令定義整理出來的完成品，並與程式碼逐項對照；你在 Copilot 裡自己執行時，措辭會不同，但檔案與章節結構一致。

## Agent Mode 練習（看完示範後自己試試）

目前這三項功能**刻意沒有做**（001 規格的 Assumptions／不在範圍內）。請在 Copilot Chat 的 **Agent 模式**輸入，並遵守 `.specify/memory/constitution.md`。
練習 2、3 示範用 Spec Kit 的方式「先規格、再實作」：一次只下一個指令，依 `docs/speckit-walkthrough.md` 的步驟前進（`/speckit-clarify`、`/speckit-plan`、`/speckit-tasks`、`/speckit-analyze`、`/speckit-implement`、`/speckit-converge`）。

**練習 1：商品搜尋與分類篩選（直接用 Agent Mode）**

```text
請為商品列表（/Products）新增「關鍵字搜尋」與「分類篩選」。先不要修改檔案，先給我計畫。
需求：上方有搜尋框與分類下拉選單（分類來自資料庫現有商品的 Category）；搜尋比對商品名稱，可與分類篩選同時使用；
使用 GET 查詢字串；沒有結果時顯示「找不到符合的商品」。
請遵守 #file:.specify/memory/constitution.md：查詢邏輯放在 ProductsController、View 不查資料庫、不新增套件與 Migration。
我確認計畫後再實作，完成後執行 dotnet build（零錯誤、零警告）並列出修改的檔案。
```

**練習 2：結帳時檢查並扣減庫存（Spec Kit）**

```text
/speckit-specify 結帳時要檢查並扣減庫存：購物車內任何商品的數量超過庫存時，不可成立訂單，並明確告訴顧客是哪個商品、目前剩餘多少件；成立訂單時要扣減庫存；兩位顧客同時購買最後一件時只能有一位成功，庫存不可以變成負數。商品庫存為 0 時，商品列表與詳情要顯示「已售完」且不能加入購物車。這個功能會取代 specs/001-shopping-site 中「庫存只顯示、不檢查也不扣減」的假設，請在規格中明確寫出被取代的規則。
```

**練習 3：訂單狀態流程（Spec Kit）**

```text
/speckit-specify 訂單要有狀態：待處理、已出貨、已完成，以及已取消。新訂單預設為待處理；待處理可以變成已出貨或已取消；已出貨可以變成已完成；已完成與已取消不能再變更。店主可以在訂單詳情頁切換狀態，不合法的切換要被拒絕並顯示原因；訂單列表要顯示狀態，並可依狀態篩選。這個功能會取代 specs/001-shopping-site 中「訂單沒有狀態」的假設，請在規格中明確寫出被取代的規則。
```

## 備註

- **UI**：版面與元件取自範本參考頁；圖示與字型使用範本參考頁同樣的 Google Fonts／Material Symbols，**畫面需要網路**。範本內建的 Nucleo 圖示字型檔（`assets/fonts/nucleo*`）在這份範本複本中已損毀，因此沒有使用。

- 這個示範專案**沒有單元測試專案**，也沒有登入與權限；訂單與後台頁面對所有人開放（示範用途）。
- 製作者以 SQLite 的拋棄式副本跑過主要頁面流程，但**尚未實際連接 SQL Server 執行**（`specs/001-shopping-site/tasks.md` 的 T039 因此未勾選）；請在上課前用上面的步驟完整跑一次。
