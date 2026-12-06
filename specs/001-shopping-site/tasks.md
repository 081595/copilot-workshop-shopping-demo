---
description: "Task list for 001-shopping-site"
---

# Tasks: 購物網站（免註冊下單）

**Input**: Design documents from `/specs/001-shopping-site/`
**Prerequisites**: plan.md、spec.md、research.md、data-model.md、contracts/routes.md、quickstart.md
**Tests**: spec 未要求自動化測試，因此沒有測試任務；驗證以 quickstart.md 與 spec 的 Acceptance Scenarios 為準。
**Organization**: 依使用者故事分組，每個故事都可獨立實作與驗證。

## Format: `[ID] [P?] [Story] Description`

- **[P]**: 可平行進行（不同檔案、無相依）
- **[Story]**: 所屬使用者故事（US1–US5）
- 路徑 `App/` 代表 `src/ShoppingDemo/`

---

## Phase 1: Setup（專案骨架）

**Purpose**: 專案初始化與開發工具

- [x] T001 建立 ASP.NET Core MVC 專案 `App/ShoppingDemo.csproj`（.NET 10；EF Core SqlServer／Design 固定 10.0.15）
- [x] T002 [P] 以 local tool 管理 dotnet-ef：`.config/dotnet-tools.json`（10.0.15）
- [x] T003 [P] 開發環境檔：`docker-compose.yml`（SQL Server 2022）、`.env.example`（佔位密碼）、`.gitignore`（排除 `.env`、`bin/`、`obj/`）
- [x] T004 [P] 設定檔：`App/appsettings.json`（連線字串，僅佔位密碼）、`App/appsettings.Development.json`、`App/Properties/launchSettings.json`

---

## Phase 2: Foundational（阻擋型前置工作）

**Purpose**: 所有使用者故事都依賴的資料層與版面；完成前不得開始任何故事

**⚠️ CRITICAL**: 沒有完成本階段，不可實作任何使用者故事

- [x] T005 [P] 建立 `Product` 實體與繁體中文驗證：`App/Models/Product.cs`
- [x] T006 [P] 建立 `Cart`、`CartItem` 實體（含計算屬性）：`App/Models/Cart.cs`、`App/Models/CartItem.cs`
- [x] T007 [P] 建立 `Order`、`OrderItem` 實體（快照欄位）：`App/Models/Order.cs`、`App/Models/OrderItem.cs`
- [x] T008 建立 `AppDbContext`：關聯、刪除行為（Cascade／SetNull）、`(CartId, ProductId)` 唯一索引：`App/Data/AppDbContext.cs`（依賴 T005–T007）
- [x] T009 在 `AppDbContext` 加入 10 項繁體中文種子商品（`HasData`）：`App/Data/AppDbContext.cs`
- [x] T010 產生 Migration：`dotnet tool run dotnet-ef migrations add InitialCreate` → `App/Migrations/*_InitialCreate.cs`、`*.Designer.cs`、`AppDbContextModelSnapshot.cs`（依賴 T008、T009）
- [x] T011 設定 `App/Program.cs`：MVC、DbContext、Session、`CartService`／`OrderService` 註冊、中文編碼、Admin Area 路由
- [x] T012 [P] 共用版面與預設資源：`App/Views/Shared/_Layout.cshtml`（導覽、成功訊息區）、`_ValidationScriptsPartial.cshtml`、`Error.cshtml`（繁體中文）、`App/Views/_ViewImports.cshtml`、`_ViewStart.cshtml`、`App/Models/ErrorViewModel.cs`、`App/wwwroot/**`

**Checkpoint**: 資料庫結構與版面就緒，可以開始各使用者故事

---

## Phase 3: User Story 1 - 顧客瀏覽商品（Priority: P1）🎯 MVP

**Goal**: 顧客可以瀏覽商品列表與詳情
**Independent Test**: quickstart 情境 1、2（FR-001、FR-002）

- [x] T013 [US1] 實作 `ProductsController`（`Index`、`Details`；不存在回 404）：`App/Controllers/ProductsController.cs`
- [x] T014 [P] [US1] 商品列表頁（卡片、加入購物車表單）：`App/Views/Products/Index.cshtml`
- [x] T015 [P] [US1] 商品詳情頁（數量輸入）：`App/Views/Products/Details.cshtml`
- [x] T016 [P] [US1] 首頁（最新上架 4 項）：`App/Controllers/HomeController.cs`、`App/Views/Home/Index.cshtml`

**Checkpoint**: 此時網站已能當線上型錄使用

---

## Phase 4: User Story 2 - 顧客使用購物車（Priority: P1）

**Goal**: 顧客能加入、修改、移除購物車項目並看到金額
**Independent Test**: quickstart 情境 3–6（FR-003～FR-009）

- [x] T017 [US2] 實作 `CartService`：以 Session 記住購物車編號；加入（累加、上限 99）、更新（小於 1 即移除）、移除、計數；所有項目操作限定目前購物車：`App/Services/CartService.cs`
- [x] T018 [US2] 實作 `CartController`（`Index`、`Add`、`Update`、`Remove`；POST 皆有防偽權杖）：`App/Controllers/CartController.cs`（依賴 T017）
- [x] T019 [P] [US2] 購物車頁（空狀態、更新、移除、合計）：`App/Views/Cart/Index.cshtml`
- [x] T020 [P] [US2] 導覽列數量徽章：`App/ViewComponents/CartBadgeViewComponent.cs`、`App/Views/Shared/Components/CartBadge/Default.cshtml`
- [x] T021 [US2] 在版面導覽列加入「購物車」連結與徽章：`App/Views/Shared/_Layout.cshtml`（依賴 T020）

**Checkpoint**: 此時購物車可獨立運作

---

## Phase 5: User Story 3 - 顧客免註冊結帳並成立訂單（Priority: P1）

**Goal**: 顧客填收件資料即可成立訂單
**Independent Test**: quickstart 情境 7–9（FR-010～FR-012）

- [x] T022 [P] [US3] 結帳表單 ViewModel 與驗證訊息：`App/Models/CheckoutViewModel.cs`
- [x] T023 [US3] 實作 `OrderService.CreateFromCartAsync`：複製名稱與單價快照、計算總額、刪除購物車，單次 `SaveChanges`：`App/Services/OrderService.cs`（依賴 T017）
- [x] T024 [US3] 實作 `OrdersController.Checkout`（GET／POST；空車導回購物車；驗證失敗保留輸入）：`App/Controllers/OrdersController.cs`（依賴 T022、T023）
- [x] T025 [P] [US3] 結帳頁（左：收件資料；右：訂單內容）：`App/Views/Orders/Checkout.cshtml`

**Checkpoint**: 購物、結帳流程可完整走完

---

## Phase 6: User Story 4 - 店主查看訂單（Priority: P2）

**Goal**: 店主能看到所有訂單與明細
**Independent Test**: quickstart 情境 10（FR-013、FR-014）

- [x] T026 [US4] 在 `OrdersController` 加入 `Index`（新到舊）與 `Details`（不存在回 404）：`App/Controllers/OrdersController.cs`
- [x] T027 [P] [US4] 訂單列表頁：`App/Views/Orders/Index.cshtml`
- [x] T028 [P] [US4] 訂單詳情頁：`App/Views/Orders/Details.cshtml`
- [x] T029 [US4] 在版面導覽列加入「訂單」連結：`App/Views/Shared/_Layout.cshtml`

**Checkpoint**: 店主可查看所有訂單

---

## Phase 7: User Story 5 - 店主自行維護商品（Priority: P2）

**Goal**: 店主能新增、修改、刪除商品
**Independent Test**: quickstart 情境 11–13（FR-015、FR-016）

- [x] T030 [US5] 實作 `Areas/Admin` 的 `ProductsController`（Index、Create、Edit、Delete；`[Bind]` 白名單、防偽權杖、成功訊息）：`App/Areas/Admin/Controllers/ProductsController.cs`
- [x] T031 [P] [US5] Admin 區域的 View 設定：`App/Areas/Admin/Views/_ViewImports.cshtml`、`_ViewStart.cshtml`
- [x] T032 [P] [US5] 商品管理列表頁：`App/Areas/Admin/Views/Products/Index.cshtml`
- [x] T033 [P] [US5] 新增／編輯頁：`App/Areas/Admin/Views/Products/Create.cshtml`、`Edit.cshtml`
- [x] T034 [P] [US5] 刪除確認頁（說明對訂單與購物車的影響）：`App/Areas/Admin/Views/Products/Delete.cshtml`
- [x] T035 [US5] 在版面導覽列加入「後台商品管理」連結：`App/Views/Shared/_Layout.cshtml`

**Checkpoint**: 五個使用者故事皆可獨立運作

---

## Phase 8: Polish & Cross-Cutting Concerns

- [x] T036 `dotnet build` 零錯誤、零警告（Constitution「完成標準」）
- [x] T037 以 SQLite 拋棄式副本跑 quickstart 的 HTTP 煙霧測試（情境 1–13；副本已刪除，不納入版本控制）
- [x] T038 [P] 文件：`README.md`、`docs/speckit-walkthrough.md`、`.github/copilot-instructions.md`（與 constitution 一致）
- [ ] T039 在真實 SQL Server（Docker Compose）上完整執行 `quickstart.md`（**尚未完成**：製作環境沒有 Docker；請上課前實際跑一次）

---

## Phase 9: UI 範本遷移（Constitution 原則 VII）

> 把初版的預設 Bootstrap 畫面全部換成 Material Dashboard PRO；功能與資料不變。參考頁在 `frontend-template/material-dashboard-pro/pages/`。

- [x] T040 版面：`src/ShoppingDemo/Views/Shared/_Layout.cshtml` 改為範本的 sidenav + navbar，以 `~/mdp/css/material-dashboard.min.css`、`~/mdp/js/…` 引用；`CartBadge` 改用範本 badge；移除 `wwwroot/lib/bootstrap` 與 `_Layout.cshtml.css`（參考頁：`ecommerce/products/products-list.html`）
- [x] T041 [US1][US2] 首頁、商品列表、商品詳情、購物車：範本的 card、table、badge、`btn bg-gradient-dark`（參考頁：`ecommerce/products/products-list.html`、`product-page.html`）
- [x] T042 [US3][US4] 結帳、訂單列表、訂單明細：範本的 card、table、`input-group-static` 表單、list-group（參考頁：`ecommerce/orders/list.html`、`details.html`）
- [x] T043 [US5] 後台商品列表／新增／編輯／刪除：範本的 card、table、表單元件（參考頁：`ecommerce/products/products-list.html`、`new-product.html`、`edit-product.html`）

---

## Dependencies & Execution Order

- **Phase 1 → Phase 2**：Setup 完成後才能進行 Foundational。
- **Phase 2 阻擋所有使用者故事**（資料層、版面、Program.cs）。
- **US1（Phase 3）** 最先做，可獨立交付（線上型錄）。
- **US2（Phase 4）** 依賴 Foundational 與商品資料；**US3（Phase 5）** 依賴 US2 的 `CartService`；**US4（Phase 6）** 依賴 US3 成立的訂單才有內容可看；**US5（Phase 7）** 與 US1–US4 彼此獨立，僅共用 Foundational。
- 同一個檔案的任務（例如 `_Layout.cshtml` 的 T021、T029、T035，`OrdersController.cs` 的 T024、T026）不可標 [P]，須依序進行。

### Parallel Example（Phase 2）

```text
同時進行：T005 Product、T006 Cart/CartItem、T007 Order/OrderItem、T012 版面與預設資源
之後依序：T008 → T009 → T010 → T011
```

## Implementation Strategy

1. **MVP**：Phase 1 → Phase 2 → Phase 3（US1），先有線上型錄，可立即展示。
2. 再加 US2（購物車）→ US3（結帳）：得到可下單的完整流程。
3. 最後 US4（看訂單）與 US5（維護商品）；各階段完成後都用 `dotnet build` 與 quickstart 對應情境驗證。

## 與 spec 的追溯

| 使用者故事 | 功能需求 | 任務 |
|---|---|---|
| US1 瀏覽商品 | FR-001、FR-002、FR-018 | T005、T009、T013–T016 |
| US2 購物車 | FR-003～FR-009 | T006、T017–T021 |
| US3 結帳 | FR-010～FR-012 | T007、T022–T025 |
| US4 查看訂單 | FR-013、FR-014 | T026–T029 |
| US5 維護商品 | FR-015、FR-016 | T030–T035 |
| 共通 | FR-017 | T012（繁體中文與金額格式） |
