# Copilot 專案指引（購物網站示範）

> 完整原則與理由請見 `.specify/memory/constitution.md`（以它為準）；這份是給 Copilot 每次對話自動載入的精簡版。

## 工作方式（Spec Kit / SDD）

- 本專案使用 GitHub Spec Kit：`/speckit-constitution` → `/speckit-specify` → `/speckit-clarify` → `/speckit-plan` → `/speckit-tasks` → `/speckit-analyze` → `/speckit-implement` → `/speckit-converge`。
- 規格在 `specs/<編號>-<名稱>/`（`spec.md`、`plan.md`、`data-model.md`、`tasks.md`…）。**規格先於程式**：行為變更先改規格，再改程式。
- 實作時依 `tasks.md` 的順序進行，完成一項就勾選；規格不明確或互相矛盾時**停下來詢問**，不要猜測。
- 不要做規格「Assumptions」與「不在範圍內」所排除的功能（例如登入、金流）。

## 技術堆疊

- ASP.NET Core MVC（.NET 10）、EF Core 10.0.15（SQL Server）、Razor Views、Material Dashboard PRO（UI 範本，內含 Bootstrap 5.3.3）
- 不使用 Identity / 登入驗證（示範專案刻意省略）；專案位置：`src/ShoppingDemo/`

## 程式碼慣例

- 命名空間與資料夾一致：`Models/`、`Data/`、`Services/`、`Controllers/`、`Views/<Controller 名稱>/`、`Areas/Admin/...`
- Controller 名稱用複數（`ProductsController`），Model 用單數（`Product`）；Action 一律 `async/await`
- 跨多個實體的商業規則（購物車、結帳）放在 `Services/`，Controller 保持精簡；View 不查資料庫
- POST Action 一律 `[ValidateAntiForgeryToken]`、`[Bind]` 白名單，並檢查 `ModelState.IsValid`
- 啟用 Nullable：可為空用 `?`；避免用 `!` 壓掉警告
- 金額一律 `decimal`（新台幣，顯示到元），顯示 `NT$ 1,290`（`ToString("N0")`）；允許商品圖片（只存路徑）與測試專案（核心 Services 單元測試＋一條 Playwright E2E 主流程；100% 覆蓋率與 TDD 為課後挑戰）
- 購物車項目操作必須限定在「目前 Session 的購物車」內

## 資料庫

- 開發以本機 SQL Server 2019 以上為準（教室電腦已預裝）；Docker Compose 只作為自己電腦沒有 SQL Server 時的備案
- 修改 Model 後用 `dotnet tool run dotnet-ef migrations add <名稱>`，再 `dotnet tool run dotnet-ef database update`；不要手動修改已產生的 Migration
- 連線字串在 `appsettings.json`（依教室電腦實際設定調整；repo 內僅範例佔位字串）。自己電腦改用 Docker 時，真實密碼放 `.env`，不得提交

## UI 與文字

- 介面文字、驗證訊息、文件使用繁體中文（台灣用語）；欄位名稱用 `[Display(Name = "...")]`
- **前端 UI MUST 使用 Material Dashboard PRO 範本**（`docs/frontend-template/material-dashboard-pro/`；原則 VII）：先看 `pages/` 的參考頁，重用其 HTML 結構、元件與 CSS class
- 在 `_Layout.cshtml` 以 `~/mdp/css/material-dashboard.min.css`、`~/mdp/js/core/bootstrap.min.js` 這類路徑引用（`Program.cs` 已把範本 assets 對應到 `/mdp/`；`dotnet publish` 會帶上 `mdp-assets/`）；不要複製進 `wwwroot`、不要修改範本檔
- **圖示使用 Material Symbols Rounded**（與範本參考頁相同，需載入 Google Fonts）。本份範本的 Nucleo 字型檔（`assets/fonts/nucleo*`）已損壞，不要引用 `nucleo-icons.css`、`nucleo-svg.css` 或這些字型檔
- **不得新增任何其他 UI 框架或樣式庫**（Tailwind、MUI、其他 Bootstrap 佈景、其他圖示庫等）；補充樣式只寫在 `wwwroot/css/site.css`
- English: Frontend UI MUST use the Material Dashboard PRO template; reuse its components/classes; MUST NOT add any other UI framework or style library.

## 完成標準

- `dotnet build` 零錯誤、零警告；新功能補上 Controller、View 與導覽連結
- `tasks.md` 對應任務已勾選，規格與程式一致
