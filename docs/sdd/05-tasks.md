# 05 任務分解（Tasks）

> 依據：`02-system-spec.md`、`03-feature-spec.md`、`04-data-model.md`
> 每個任務可獨立實作與驗證，並標明：對應規格項目、實際產生／修改的檔案。
> 路徑中的 `App/` 代表 `src/ShoppingDemo/`。全部任務已完成（☑）。

## 總覽

| 任務 | 名稱 | 對應規格 | 狀態 |
|---|---|---|---|
| T01 | 專案骨架與開發工具 | 系統規格 §2、§5、NFR-01 | ☑ |
| T02 | 資料模型與種子資料 | 資料模型 §2–§5 | ☑ |
| T03 | EF Core Migration | 資料模型 | ☑ |
| T04 | 前台商品瀏覽 | F-01、F-02 | ☑ |
| T05 | 後台商品管理 | F-03 | ☑ |
| T06 | 購物車 | F-04、F-05 | ☑ |
| T07 | 結帳與訂單 | F-06、F-07、F-08 | ☑ |
| T08 | 首頁與全站導覽 | 系統規格 §4 | ☑ |
| T09 | 建置與煙霧測試 | 驗收條件、NFR-01 | ☑ |
| T10 | 文件與工作坊練習 | — | ☑ |

---

## T01 專案骨架與開發工具 ☑

- **對應**：系統規格 §2 技術堆疊、§5 設定與機密、NFR-01
- **內容**：
  - [x] 建立 ASP.NET Core MVC 專案（.NET 10），EF Core 10.0.15 套件固定版本
  - [x] dotnet-ef 以 local tool 管理（`dotnet tool restore`）
  - [x] `docker-compose.yml`（SQL Server 2022）、`.env.example`（佔位密碼）、`.gitignore` 排除 `.env`
  - [x] `Program.cs`：MVC、DbContext、Session、服務註冊、Admin Area 路由
- **產出檔案**：
  - `.config/dotnet-tools.json`、`docker-compose.yml`、`.env.example`、`.gitignore`
  - `App/ShoppingDemo.csproj`、`App/Program.cs`、`App/appsettings.json`、`App/appsettings.Development.json`
  - `App/Properties/launchSettings.json`、`App/wwwroot/**`（預設 Bootstrap 與 jQuery 驗證套件）

## T02 資料模型與種子資料 ☑

- **對應**：資料模型 §2–§5；F-03 欄位驗證規則；F-06 結帳欄位驗證
- **內容**：
  - [x] `Product`、`Cart`、`CartItem`、`Order`、`OrderItem` 實體與 DataAnnotations（繁體中文訊息）
  - [x] `CheckoutViewModel`（結帳表單）
  - [x] `AppDbContext`：關聯、刪除行為、`(CartId, ProductId)` 唯一索引
  - [x] 10 項繁體中文種子商品
- **產出檔案**：
  - `App/Models/Product.cs`、`Cart.cs`、`CartItem.cs`、`Order.cs`、`OrderItem.cs`、`CheckoutViewModel.cs`、`ErrorViewModel.cs`
  - `App/Data/AppDbContext.cs`

## T03 EF Core Migration ☑

- **對應**：資料模型（整體）
- **內容**：
  - [x] `dotnet tool run dotnet-ef migrations add InitialCreate`
  - [x] 確認 Migration 內含五張資料表、唯一索引、刪除行為與種子資料
- **產出檔案**：`App/Migrations/*_InitialCreate.cs`、`*_InitialCreate.Designer.cs`、`AppDbContextModelSnapshot.cs`

## T04 前台商品瀏覽 ☑

- **對應**：F-01、F-02；驗收 AC-01、AC-02
- **內容**：
  - [x] `ProductsController`：`Index`、`Details`（不存在回 404）
  - [x] 卡片式列表（含「加入購物車」表單）、詳情頁（含數量輸入）
- **產出檔案**：`App/Controllers/ProductsController.cs`、`App/Views/Products/Index.cshtml`、`Details.cshtml`

## T05 後台商品管理 ☑

- **對應**：F-03；驗收 AC-03、AC-04、AC-05
- **內容**：
  - [x] `Areas/Admin` 區域與路由 `/Admin/Products`
  - [x] `ProductsController`（Admin）：列表、新增、編輯、刪除；POST 使用防偽權杖與 `[Bind]` 白名單
  - [x] 四個 View（列表、新增、編輯、刪除確認）；成功訊息用 `TempData`
- **產出檔案**：
  - `App/Areas/Admin/Controllers/ProductsController.cs`
  - `App/Areas/Admin/Views/_ViewImports.cshtml`、`_ViewStart.cshtml`
  - `App/Areas/Admin/Views/Products/Index.cshtml`、`Create.cshtml`、`Edit.cshtml`、`Delete.cshtml`

## T06 購物車 ☑

- **對應**：F-04、F-05；驗收 AC-06、AC-07、AC-08、AC-09；NFR-04
- **內容**：
  - [x] `CartService`：以 Session 記住購物車編號；加入（累加、上限 99）、更新（小於 1 即移除）、移除（只動目前購物車）、計數
  - [x] `CartController`：`Index`、`Add`、`Update`、`Remove`
  - [x] 購物車頁（空狀態、數量更新、移除、合計）
  - [x] 導覽列數量徽章（`CartBadge` ViewComponent）
- **產出檔案**：
  - `App/Services/CartService.cs`
  - `App/Controllers/CartController.cs`、`App/Views/Cart/Index.cshtml`
  - `App/ViewComponents/CartBadgeViewComponent.cs`、`App/Views/Shared/Components/CartBadge/Default.cshtml`

## T07 結帳與訂單 ☑

- **對應**：F-06、F-07、F-08；驗收 AC-10、AC-11、AC-12、AC-13；NFR-05
- **內容**：
  - [x] `OrderService.CreateFromCartAsync`：複製名稱與單價快照、計算總額、刪除購物車，單次 `SaveChanges`（同一交易）
  - [x] `OrdersController`：`Checkout`（GET／POST）、`Index`、`Details`
  - [x] 結帳頁（左：收件資料表單；右：訂單內容）、訂單列表頁、訂單詳情頁
- **產出檔案**：
  - `App/Services/OrderService.cs`
  - `App/Controllers/OrdersController.cs`
  - `App/Views/Orders/Checkout.cshtml`、`Index.cshtml`、`Details.cshtml`

## T08 首頁與全站導覽 ☑

- **對應**：系統規格 §4 路由設計；NFR-03
- **內容**：
  - [x] `HomeController`：首頁顯示最新上架 4 項商品；錯誤頁
  - [x] 版面 `_Layout`：導覽（首頁、商品、訂單、後台商品管理、購物車）、成功訊息區
  - [x] 錯誤頁繁體中文化；`Program.cs` 設定中文直接輸出（不轉成 `&#x…;`）
- **產出檔案**：`App/Controllers/HomeController.cs`、`App/Views/Home/Index.cshtml`、`App/Views/Shared/_Layout.cshtml`、`Error.cshtml`、`App/Views/_ViewImports.cshtml`

## T09 建置與煙霧測試 ☑

- **對應**：NFR-01、驗收條件
- **內容**：
  - [x] `dotnet build`：0 錯誤、0 警告
  - [x] 以「暫時換成 SQLite 的拋棄式副本」跑完主要頁面與流程（首頁、商品、購物車累加／更新／移除、結帳驗證與成功、訂單列表／詳情、後台新增／驗證／編輯／刪除、刪除已下單商品後訂單仍可看）；測完副本已刪除
  - [ ] **未執行**：真正連 SQL Server 的流程（作者環境沒有 Docker）。上課前請在有 Docker 的電腦完整跑一次
- **產出檔案**：無（測試用副本已刪除，不納入版本控制）

## T10 文件與工作坊練習 ☑

- **內容**：
  - [x] SDD 文件組（本資料夾）
  - [x] 共用開發規範 `.github/copilot-instructions.md`、`docs/conventions.md`
  - [x] 根目錄 `README.md`：結構、執行方式、SDD 閱讀順序、三個 Agent Mode 練習
- **產出檔案**：`docs/sdd/*`、`.github/copilot-instructions.md`、`docs/conventions.md`、`README.md`
