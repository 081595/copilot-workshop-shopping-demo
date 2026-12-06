# Implementation Plan: 購物網站（免註冊下單）

**Branch**: `001-shopping-site` | **Date**: 2026-12-06 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `/specs/001-shopping-site/spec.md`

## Summary

以 ASP.NET Core MVC + EF Core（SQL Server）實作免註冊的中文購物網站：前台商品瀏覽、Session 辨識的購物車、免註冊結帳與訂單查詢，以及店主用的 Admin 區域商品維護。
技術做法：購物車內容存資料庫、Session 只存購物車編號；結帳邏輯集中在 `OrderService`，在單一交易內複製名稱與單價快照並清除購物車（見 [research.md](research.md)）。

## Technical Context

**Language/Version**: C# 14 / .NET 10（SDK 10.0.404）
**Primary Dependencies**: ASP.NET Core MVC（Razor Views）、Entity Framework Core 10.0.15（SqlServer、Design）、Material Dashboard PRO（UI 範本，內含 Bootstrap 5.3.3）與 jQuery Validation
**UI Template**: Material Dashboard PRO v3.1.0，位置 `frontend-template/material-dashboard-pro/`（MUST 使用；MUST NOT 引入其他 UI 框架或樣式庫）；經 `Program.cs` 以 `/mdp/` 提供，`_Layout.cshtml` 以 `~/mdp/css/...`、`~/mdp/js/...` 引用
**Storage**: SQL Server 2019 以上（開發：Docker `mcr.microsoft.com/mssql/server:2022-latest`）；EF Core Code First + Migration
**Testing**: 本版無自動化測試專案；以 spec 的 Acceptance Scenarios 與 [quickstart.md](quickstart.md) 手動驗證，另以 SQLite 拋棄式副本做煙霧測試
**Target Platform**: 以瀏覽器存取的 Web 應用程式（Windows／macOS／Linux 皆可開發與執行）
**Project Type**: web-service（伺服器端轉譯的 MVC Web 應用程式）
**Performance Goals**: 示範規模，不設特殊目標；一般頁面在本機開發環境可即時回應
**Constraints**: 無登入；金額為新台幣整數元；Cookie 必須啟用（Session）；密碼不得進版本控制
**Scale/Scope**: 5 個實體、4 個前台 Controller、1 個 Admin Controller、約 15 個頁面、10 項種子商品

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| 原則 | 檢查 | 結果 |
|---|---|---|
| I. 規格先於程式 | 規格已完成 Clarifications，並由 `checklists/requirements.md` 驗證；實作依 `tasks.md` | ✅ 通過 |
| II. 分層清楚、Controller 精簡 | 多實體規則放 `CartService`、`OrderService`；View 不查資料庫（CartBadge 以 ViewComponent 取得資料） | ✅ 通過 |
| III. 安全預設 | 所有 POST 有防偽權杖與 `[Bind]` 白名單；購物車操作限定目前 Session 的購物車；密碼只在 `.env`／佔位字串 | ✅ 通過 |
| IV. 資料正確與可追溯 | 只用 Migration；金額 `int`；訂單快照；建單與清購物車同一次 `SaveChanges` | ✅ 通過 |
| V. 簡單優先 | 無登入、無額外前端框架、套件固定版本、無測試專案（已在 spec 範圍外說明） | ✅ 通過 |
| VI. 繁體中文介面 | 介面文字、驗證訊息、文件皆為繁體中文 | ✅ 通過 |
| VII. UI 範本（Material Dashboard PRO） | 畫面一律使用 `frontend-template/material-dashboard-pro/` 的元件與 class；`_Layout` 經 `/mdp/` 引用；不新增其他 UI 框架或樣式庫 | ⏳ 規則已訂；既有畫面（初版為預設 Bootstrap）待以獨立的「UI 範本遷移」功能遷移，見下方 Complexity Tracking |

**Phase 1 設計後再檢查**：data-model、contracts 與上表一致，未新增違反項目 → ✅ 通過。

## Project Structure

### Documentation (this feature)

```text
specs/001-shopping-site/
├── spec.md              # /speckit-specify（含 /speckit-clarify 的 Clarifications）
├── plan.md              # 本檔（/speckit-plan）
├── research.md          # Phase 0（/speckit-plan）
├── data-model.md        # Phase 1（/speckit-plan）
├── quickstart.md        # Phase 1（/speckit-plan）
├── contracts/
│   └── routes.md        # Phase 1：HTTP 路由與表單契約
├── checklists/
│   └── requirements.md  # 規格品質檢查表（/speckit-specify 產生）
└── tasks.md             # /speckit-tasks
```

### Source Code (repository root)

```text
src/ShoppingDemo/
├── ShoppingDemo.csproj
├── Program.cs                      # DI、Session、Area 路由、中文編碼
├── appsettings.json                # 連線字串（僅佔位密碼）
├── Models/                         # Product、Cart、CartItem、Order、OrderItem、CheckoutViewModel
├── Data/AppDbContext.cs            # 關聯、刪除行為、唯一索引、種子資料
├── Migrations/                     # InitialCreate
├── Services/                       # CartService、OrderService
├── Controllers/                    # Home、Products、Cart、Orders
├── ViewComponents/                 # CartBadge
├── Areas/Admin/
│   ├── Controllers/ProductsController.cs
│   └── Views/Products/             # Index、Create、Edit、Delete
├── Views/                          # Home、Products、Cart、Orders、Shared
└── wwwroot/                        # jQuery 與驗證套件、site.css（補充樣式）；舊的預設 Bootstrap（lib/bootstrap）遷移後移除

frontend-template/
└── material-dashboard-pro/         # UI 範本（原則 VII）：assets/（css、js、fonts、img、scss）與 pages/ 參考頁；以 /mdp/ 提供
```

**Structure Decision**: 採單一專案的 ASP.NET Core MVC（Option 1 的 .NET 版本），原始碼放在 `src/ShoppingDemo/`。
後台以 Area 隔離；商業規則放 `Services/`；不另建 Repository 層與測試專案（見 research.md 決策 6、9）。

## Complexity Tracking

> 原則 VII 已訂定、既有畫面尚未遷移（暫時性不一致），其餘原則沒有違反項目。

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| 既有畫面暫時仍用預設 Bootstrap（`wwwroot/lib/bootstrap`），與原則 VII 不一致 | 功能 001 完成時尚未訂定 UI 範本規則；為了讓課程能示範「規格 → coding agent 自動套用範本」，保留現況 | 一次改完所有畫面會讓 001 的驗收與 UI 遷移混在一起；改以獨立的「UI 範本遷移」功能（見 `docs/speckit-walkthrough.md` 附錄 C）完成，完成後移除 `lib/bootstrap` 並把本列改為「無」 |
