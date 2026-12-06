# Copilot 專案指引（購物網站示範）

> 這份檔案會被 GitHub Copilot 自動讀取。規格驅動開發（SDD）的流程與文件在 `docs/sdd/`。

## 工作方式（SDD）

- **規格先於程式**：實作任何功能前，先閱讀 `docs/sdd/03-feature-spec.md`、`04-data-model.md` 中對應的項目。
- 行為要變更時，**先修改規格文件，再修改程式**，兩者必須一致。
- 任務依 `docs/sdd/05-tasks.md` 執行，一次一個；完成後勾選、並更新「產出檔案」。
- 規格不明確或互相矛盾時，**停下來詢問**，不要自行猜測。
- 不要做「不在範圍內」的功能（例如登入、金流）；需要時先提出規格變更建議。

## 技術堆疊

- ASP.NET Core MVC（.NET 10）、EF Core 10（SQL Server）、Razor Views、Bootstrap（預設範本）
- 不使用 Identity / 登入驗證（示範專案刻意省略）
- 專案位置：`src/ShoppingDemo/`

## 程式碼慣例

- 命名空間與資料夾一致：`Models/`、`Data/`、`Services/`、`Controllers/`、`Views/<Controller 名稱>/`、`Areas/Admin/...`
- Controller 名稱用複數（`ProductsController`），Model 用單數（`Product`）
- 資料存取透過注入的 `AppDbContext`；Action 一律 `async/await`
- 跨多個實體的商業規則（購物車、結帳）放在 `Services/`，Controller 保持精簡
- POST Action 一律使用 `[ValidateAntiForgeryToken]`、`[Bind]` 白名單，並檢查 `ModelState.IsValid`
- 啟用 Nullable：可為空的欄位用 `?` 標示；避免使用 `!` 壓掉警告（除非已確定不為 null）
- 不要在 View 內查詢資料庫；需要的資料由 Controller 準備（必要時建立 ViewModel）
- 金額一律使用 `int`（新台幣整數元），顯示格式 `NT$ 1,290`（`ToString("N0")`）
- 保護購物車：任何針對購物車項目的操作，都必須限定在「目前 Session 的購物車」內

## 資料庫

- 修改 Model 後，用 `dotnet tool run dotnet-ef migrations add <名稱>` 新增 Migration，再 `dotnet tool run dotnet-ef database update`
- 不要手動修改已產生的 Migration 檔
- 連線字串放在 `appsettings.json`；不要提交真實密碼（實際密碼放 `.env`，已被 `.gitignore` 排除）

## UI 與文字

- 介面文字使用繁體中文（台灣用語：例如「資料庫」「使用者」「程式」「專案」）
- 欄位顯示名稱用 `[Display(Name = "...")]`；驗證錯誤訊息用繁體中文
- 保持預設 Bootstrap 樣式，不引入額外前端框架

## 完成標準

- `dotnet build` 零錯誤、零警告
- 新功能要同步補上對應的 Controller、View 與導覽連結
- 新功能要對應到規格中的功能編號與驗收條件；規格文件同步更新
