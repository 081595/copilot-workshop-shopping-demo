# 購物網站示範（GitHub Copilot 工作坊：SDD 完成品）

ASP.NET Core MVC + SQL Server 的購物網站範例，用來示範 **規格驅動開發（Spec-Driven Development, SDD）**：
從一段客戶需求出發，依序產出系統規格、功能規格、資料模型、任務清單，再由 GitHub Copilot 依規格實作。
`docs/sdd/` 裡的文件就是產生這份程式碼的實際流程。

> 功能：商品列表／詳情、後台商品管理、購物車、免註冊結帳、訂單列表／詳情。介面為繁體中文，沒有登入機制，使用預設 Bootstrap。

## 取得專案

```bash
git clone https://github.com/jeff1121/copilot-workshop-shopping-demo.git
cd copilot-workshop-shopping-demo
```

GitHub 位置：<https://github.com/jeff1121/copilot-workshop-shopping-demo>

**工作坊講義**：[`docs/lecture/day1-12-08-講義與講稿.md`](docs/lecture/day1-12-08-講義與講稿.md)（第一場 12/8 的時間表、講稿、示範步驟與提示詞）

## 專案結構

```text
.
├── README.md
├── .config/dotnet-tools.json        # dotnet-ef 10.0.15（local tool）
├── .env.example                     # SQL Server 密碼範例（複製成 .env）
├── docker-compose.yml               # SQL Server 2022
├── .github/copilot-instructions.md  # Copilot 共用開發規範
├── docs/
│   ├── conventions.md               # 規範說明（為什麼這樣規定）
│   ├── lecture/
│   │   └── day1-12-08-講義與講稿.md  # 12/8 第一場講義與講師講稿
│   └── sdd/
│       ├── 00-spec-template.md      # 規格範本
│       ├── 01-requirement.md        # 客戶原始需求
│       ├── 02-system-spec.md        # 系統規格（架構、技術、分層）
│       ├── 03-feature-spec.md       # 功能規格（使用者故事、Given/When/Then）
│       ├── 04-data-model.md         # 資料模型（含 ER 圖）
│       ├── 05-tasks.md              # 任務分解（含對應規格與產出檔案）
│       └── prompts.md               # 每個步驟實際使用的提示詞
└── src/ShoppingDemo/
    ├── Models/                      # Product、Cart、CartItem、Order、OrderItem
    ├── Data/AppDbContext.cs         # 關聯設定與種子資料
    ├── Migrations/
    ├── Services/                    # CartService、OrderService（商業規則）
    ├── Controllers/                 # Home、Products、Cart、Orders
    ├── Areas/Admin/                 # 後台商品管理（/Admin/Products）
    ├── ViewComponents/              # 導覽列購物車徽章
    └── Views/
```

## 需要安裝

- **.NET SDK 10.0**（開發時使用 10.0.404）
- **Docker Desktop**，映像檔 `mcr.microsoft.com/mssql/server:2022-latest`；或自備 **SQL Server 2019 以上**
- **VS Code**，安裝 **C# Dev Kit** 與 **GitHub Copilot**（需要 Copilot 授權）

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

- 前台：`/`、`/Products`、`/Cart`、`/Orders`
- 後台：`/Admin/Products`
- 檔案中的 SA 密碼只是**範例佔位字串**，請改成你自己的；`.env` 已被 `.gitignore` 排除，請勿提交。

## 如何閱讀 SDD 流程

依編號由上到下讀 `docs/sdd/`，每份文件都是下一份的輸入：

1. `00-spec-template.md`：規格範本，之後自己寫規格時直接複製使用
2. `01-requirement.md`：客戶的原始需求（保持原樣）
3. `02-system-spec.md`：把需求變成技術決策與分層架構
4. `03-feature-spec.md`：功能、使用者故事與 Given/When/Then 驗收條件
5. `04-data-model.md`：實體、欄位、關聯、刪除行為（含 mermaid ER 圖）
6. `05-tasks.md`：任務清單，每一項都連回規格項目與實際產出的檔案
7. `prompts.md`：每一步交給 Copilot 的提示詞，以及每一步的人工檢查點

共用規範見 `.github/copilot-instructions.md`；Copilot 每次對話都會自動遵守。

## Agent Mode 練習（看完示範後自己試試）

目前這三項功能**刻意沒有做**（規格的「不在範圍內」）。請先依 SDD 精神：**先改規格文件，再讓 Agent Mode 實作**，
並遵守 `.github/copilot-instructions.md`。

**練習 1：商品搜尋與分類篩選**

```text
請依照 SDD 流程為商品列表新增「關鍵字搜尋與分類篩選」。先更新 docs/sdd/03-feature-spec.md
（新增功能編號與 Given/When/Then 驗收條件），再修改 ProductsController 與 Views/Products/Index.cshtml：
上方加搜尋框與分類下拉選單（分類來自資料庫現有的 Category），支援同時搜尋名稱與篩選分類，
並在沒有結果時顯示提示。完成後執行 dotnet build 並勾選 05-tasks.md。
```

**練習 2：結帳時檢查並扣減庫存**

```text
請依照 SDD 流程在結帳時檢查並扣減庫存。先更新 docs/sdd/03-feature-spec.md 與 02-system-spec.md：
庫存不足時不可成立訂單，並明確列出哪個商品庫存不足；成立訂單時要在同一個交易內扣減 Product.Stock，
且要避免兩位顧客同時購買造成庫存變成負數。再修改 Services/OrderService.cs 與相關 View，
必要時新增 Migration。完成後說明你如何處理併發問題。
```

**練習 3：訂單狀態流程**

```text
請依照 SDD 流程為訂單新增狀態：待處理 → 已出貨 → 已完成，以及可從「待處理」取消。
先更新 docs/sdd/03-feature-spec.md 與 04-data-model.md（含狀態轉換規則與不允許的轉換），
再為 Order 新增 Status 欄位（列舉）與 Migration，在訂單列表顯示狀態，
並在訂單詳情提供合法的狀態切換按鈕（不合法的轉換要被拒絕）。完成後執行 dotnet build 並勾選 05-tasks.md。
```

## 備註

- 這個示範專案**沒有單元測試專案**，也沒有登入與權限；訂單頁面會顯示所有訂單。
- 製作者以 SQLite 的拋棄式副本跑過主要頁面流程，但**尚未實際連接 SQL Server 執行**；請在上課前用上面的步驟完整跑一次。
