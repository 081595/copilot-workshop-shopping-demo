# 購物網站示範 Constitution

## Core Principles

### I. 規格先於程式（Spec-First）

所有功能 MUST 先有規格再有程式：依序經過 `spec.md` → `plan.md` → `tasks.md`，再實作。
行為要變更時，MUST 先修改規格（或建立新功能的規格），再修改程式，兩者不得不一致。
規格不明確、互相矛盾時，MUST 停下來釐清（`/speckit-clarify`），不得自行猜測。
不屬於規格「Assumptions／不在範圍內」以外的功能，MUST NOT 擅自加入。

*理由：規格可審查、可驗收；AI 的產出才能有明確的對照標準，避免悄悄擴大範圍。*

### II. 分層清楚、Controller 精簡

- 專案以 ASP.NET Core MVC 組成：`Models/`、`Data/`、`Services/`、`Controllers/`、`Views/`、`Areas/Admin/`。
- 單純的查詢 MAY 由 Controller 直接使用注入的 `AppDbContext`；**牽涉多個實體的商業規則**（購物車累加、結帳建單）MUST 放在 `Services/`。
- View MUST NOT 查詢資料庫；需要的資料由 Controller 準備（必要時建立 ViewModel）。
- 命名：Controller 用複數（`ProductsController`），Model 用單數（`Product`）；命名空間與資料夾一致；所有 Action 使用 `async/await`。
- 啟用 Nullable：可為空的欄位 MUST 用 `?` 標示；避免用 `!` 壓掉警告，除非已確定不為 null。

*理由：重要規則集中在 Service，才容易審查與測試；Controller 與 View 保持單純。*

### III. 安全預設（Secure by Default）

- 所有 POST Action MUST 使用 `[ValidateAntiForgeryToken]`、`[Bind]` 白名單，並檢查 `ModelState.IsValid`。
- 任何針對購物車項目的操作，MUST 限定在「目前 Session 的購物車」內；不得因為猜得到項目編號就能動到別人的購物車。
- 機密 MUST NOT 進入版本控制：連線字串密碼在 repo 內只能是範例佔位字串，真正密碼放 `.env`（已被 `.gitignore` 排除）。
- 外部輸入（表單、查詢字串）MUST 驗證，並一律使用 EF Core 參數化查詢，不得拼接 SQL。

*理由：購物車與結帳是對外入口，CSRF、過度繫結與越權存取是最常見的風險。*

### IV. 資料正確與可追溯

- 資料庫結構的變更 MUST 透過 EF Core Migration（`dotnet tool run dotnet-ef migrations add <名稱>`），MUST NOT 手動修改已產生的 Migration。
- 金額一律使用 `decimal`（新台幣，顯示到元），顯示格式為 `NT$ 1,290`（`ToString("N0")`）；不得使用 `float`／`double`。
- 訂單 MUST 保存下單當下的商品名稱與單價（快照），商品之後被修改或刪除，歷史訂單仍須正確。
- 「建立訂單、複製快照、清除購物車」MUST 在同一個交易（單次 `SaveChanges`）內完成。

*理由：訂單是財務紀錄；快照與交易邊界是它正確的前提。*

### V. 簡單優先（Simplicity）

- 示範專案刻意不做：登入／會員、金流、物流、後台權限。需要時 MUST 先以規格提出，再決定是否納入。
- 商品圖片允許，但只存圖片路徑字串，使用 UI 範本內建的示範圖，不做上傳功能。
- 允許建立測試專案：核心 Services 要有單元測試，另以 Playwright 撰寫一條端對端主流程測試；覆蓋率 100% 與 TDD 為課後挑戰，課堂不強制。
- 前端樣式一律依原則 VII 使用 UI 範本，MUST NOT 引入額外前端框架；NuGet 套件版本固定（EF Core 10.0.15），新增套件前先說明理由。
- 一次只做一個任務；每個任務完成後 MUST 能 `dotnet build` 通過。

*理由：這個專案要在工作坊內被讀懂；複雜度越低，越能聚焦在「規格驅動」本身。*

### VI. 繁體中文介面（台灣用語）

- 所有介面文字、驗證訊息、規格與文件 MUST 使用繁體中文（台灣用語，例如「資料庫」「使用者」「程式」「專案」）。
- 欄位顯示名稱使用 `[Display(Name = "...")]`；驗證錯誤訊息使用繁體中文。

*理由：使用者與學員都是以繁體中文閱讀與溝通。*

### VII. UI 範本：Material Dashboard PRO（UI Template）

- 所有前端 UI（Razor View、`_Layout`、表單、表格、卡片、按鈕、圖表、登入頁、錯誤頁）MUST 使用 **Material Dashboard PRO v3.1.0**（Bootstrap 5.3.3 靜態範本），範本位置：`docs/frontend-template/material-dashboard-pro/`。
- 開發前端時 MUST 先查閱範本參考頁（`docs/frontend-template/material-dashboard-pro/pages/`：`dashboards/`、`ecommerce/products|orders`、`authentication/`、`account/invoice.html`），**重用**其 HTML 結構、元件與 CSS class（`card`、`navbar`、`table`、`badge`、`btn bg-gradient-*`、`form-control`、Material Symbols Rounded 圖示…），MUST NOT 自行發明替代的元件樣式。
- 圖示 MUST 使用與範本參考頁相同的 **Material Symbols Rounded**（Google Fonts：`family=Material+Symbols+Rounded`）。本份範本收錄的 Nucleo 字型檔（`assets/fonts/nucleo*`）已損壞，MUST NOT 在 `_Layout` 或其他畫面引用 `nucleo-icons.css`、`nucleo-svg.css` 或這些字型檔；參考頁裡的 Nucleo／Font Awesome markup 僅供對照版面，不要照抄其圖示引用。
- 範本的 CSS／JS MUST 透過 `/mdp/...` 路徑在 `Views/Shared/_Layout.cshtml` 引用（`Program.cs` 已把範本 `assets/` 對應到 `/mdp/`，例如 `~/mdp/css/material-dashboard.min.css`）；MUST NOT 複製第二份到 `wwwroot`，MUST NOT 修改範本原始檔。`dotnet publish` 會把 `assets/` 複製到發佈目錄的 `mdp-assets/`（不是 `wwwroot`），由 `Program.cs` 提供 `/mdp/`。
- MUST NOT 新增任何其他 UI 框架或樣式庫：Tailwind、MUI、Bulma、Foundation、其他 Bootstrap 佈景（Bootswatch 等）、獨立的 Bootstrap 套件（範本已內含 Bootstrap 5.3.3，完成遷移後 MUST NOT 再載入 `~/lib/bootstrap`）、其他圖示庫。需要補充樣式時，只能寫在 `wwwroot/css/site.css`，且僅限覆寫範本變數或 class。
- 範本沒有的元件，MUST 先用範本現有 class 組合；仍不足時，MUST 在 `plan.md` 的「Complexity Tracking」說明理由後才能新增，且不得引入新的框架。
- 規格的 `plan.md` MUST 在 Technical Context 與 Constitution Check 中寫明「UI 範本：Material Dashboard PRO」；`tasks.md` 中涉及畫面的任務 MUST 註明使用的範本參考頁。

*理由：統一的視覺語言與可重用的元件，讓 coding agent 讀到規格就能直接套用，不必每次重新選型、也避免多套樣式互相衝突。*

> English keywords: Frontend UI MUST be built with the Material Dashboard PRO template in `docs/frontend-template/material-dashboard-pro/`; reuse its components and CSS classes; MUST NOT add Tailwind, MUI, other Bootstrap themes or any other UI framework / style library.

## 技術限制

- 執行環境：.NET 10（SDK 10.0.404）、ASP.NET Core MVC、EF Core 10.0.15（SQL Server）。
- 資料庫：本機 SQL Server 2019 以上（教室電腦預裝）；Docker Compose 只作為自己電腦的備案。
- 工具：`dotnet-ef` 以 local tool 管理（`.config/dotnet-tools.json`，版本 10.0.15）。
- 專案位置：`src/ShoppingDemo/`；功能規格位置：`specs/<編號>-<名稱>/`。
- 前端：Material Dashboard PRO v3.1.0（Bootstrap 5.3.3、原生 JS），位置 `docs/frontend-template/material-dashboard-pro/`，以 `/mdp/` 路徑提供（見原則 VII）；圖示使用 Material Symbols Rounded（需要網路載入 Google Fonts），不得引用已損壞的 Nucleo 字型；jQuery 與 jQuery Validation 僅用於表單驗證。

## 開發流程與品質關卡

- 流程：`/speckit-constitution` → `/speckit-specify` → `/speckit-clarify` → `/speckit-plan` → `/speckit-tasks` → `/speckit-analyze` → `/speckit-implement` → `/speckit-converge`。
- 完成標準：`dotnet build` 零錯誤、零警告；新功能要補上對應的 Controller、View 與導覽連結；`tasks.md` 中對應任務已勾選；規格與程式一致。
- `plan.md` 的「Constitution Check」MUST 逐條對照本文件（含原則 VII 的 UI 範本）；若需違反，MUST 在「Complexity Tracking」說明理由。
- Pull Request／審查 MUST 檢查是否符合上述原則。

## Governance

本 Constitution 優先於其他開發慣例；`.github/copilot-instructions.md` 是它的精簡版（讓 Copilot 每次對話自動遵守），兩者不得衝突，以本文件為準。
修訂 MUST 以 `/speckit-constitution` 進行，說明修改理由並調整版本號：新增或移除原則為 MINOR，措辭澄清為 PATCH，原則的根本改變為 MAJOR。

**Version**: 1.2.2 | **Ratified**: 2026-12-06 | **Last Amended**: 2026-12-08

**1.2.2（2026-12-08）**：原則 V 測試要求措辭調整（PATCH）——課堂只要求核心 Services 單元測試加一條 Playwright 主流程；覆蓋率 100% 與 TDD 改為課後挑戰，與 `docs/SDD_SHOPPING_SITE_STEPS.md` 一致。已同步 `.github/copilot-instructions.md`。

**1.2.1（2026-12-07）**：開發基準改為本機 SQL Server 2019 以上（教室電腦預裝）；Docker Compose 只作為自己電腦的備案（PATCH）。已同步 `.github/copilot-instructions.md`。

**1.2.0（2026-12-07）**：放寬原則 IV、V（MINOR），與 `docs/SDD_SHOPPING_SITE_STEPS.md` 一致——金額改用 `decimal`；允許商品圖片（僅存路徑）；允許測試專案（TDD、Playwright 端對端測試、覆蓋率目標 100%）。已同步 `.github/copilot-instructions.md`。

**1.1.1（2026-12-06）**：原則 VII 措辭澄清（PATCH）——圖示改為 Material Symbols Rounded；註明本份範本的 Nucleo 字型檔已損壞、不得引用；並說明 `dotnet publish` 會把 assets 複製到 `mdp-assets/`。已與 `.github/copilot-instructions.md`、`docs/frontend-template/material-dashboard-pro/README.md` 同步。
