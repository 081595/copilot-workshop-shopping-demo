# 02 系統規格（System Spec）

> 依據：`01-requirement.md`　版本：v1.0　範本：`00-spec-template.md`

## 1. 目標與範圍

建立一個「免註冊」的中文購物網站示範系統：商品瀏覽、購物車、結帳、訂單查詢，以及店主用的商品維護後台。
本專案同時是 GitHub Copilot 工作坊的 SDD 示範成品，因此刻意保持小而完整。

## 2. 技術堆疊

| 項目 | 選用 | 說明 |
|---|---|---|
| 執行環境 | .NET 10（SDK 10.0.404） | 長期支援（LTS）版本 |
| Web 框架 | ASP.NET Core MVC | Controller + Razor View |
| 資料存取 | Entity Framework Core 10.0.15 | Code First + Migration；套件版本固定 |
| 資料庫 | SQL Server 2019 以上 | 開發用 Docker 映像 `mcr.microsoft.com/mssql/server:2022-latest` |
| 前端 | Razor + 預設 Bootstrap | 不引入額外前端框架 |
| 狀態保存 | Session（Cookie） | 只存「購物車編號」，購物車內容在資料庫 |
| 工具 | dotnet-ef 10.0.15（local tool） | 由 `.config/dotnet-tools.json` 管理 |

## 3. 分層架構

```mermaid
flowchart TD
    Browser[瀏覽器] --> C[Controllers<br/>Home / Products / Cart / Orders<br/>Areas/Admin/Products]
    C --> S[Services<br/>CartService / OrderService]
    C --> D[(AppDbContext<br/>EF Core)]
    S --> D
    D --> DB[(SQL Server)]
    C --> V[Razor Views<br/>+ CartBadge ViewComponent]
```

| 層 | 資料夾 | 職責 |
|---|---|---|
| 表現層 | `Controllers/`、`Areas/Admin/Controllers/`、`Views/` | 接收請求、驗證輸入（ModelState）、選擇 View；不寫商業規則 |
| 服務層 | `Services/` | 購物車與結帳的商業規則（累加數量、快照、清空購物車） |
| 資料層 | `Data/`、`Models/`、`Migrations/` | 實體、關聯設定、種子資料 |

規則：

- Controller 單純的查詢可直接用 `AppDbContext`；**牽涉多個實體的規則一律放 Service**。
- View 不查資料庫，需要的資料由 Controller 準備。
- 金額一律使用 `int`（新台幣整數元）。

## 4. 路由設計

| 路徑 | 說明 |
|---|---|
| `/` | 首頁（最新上架 4 項商品） |
| `/Products`、`/Products/Details/{id}` | 商品列表、詳情 |
| `/Cart`、`POST /Cart/Add\|Update\|Remove` | 購物車 |
| `/Orders/Checkout`、`/Orders`、`/Orders/Details/{id}` | 結帳、訂單列表、訂單明細 |
| `/Admin/Products/...` | 後台商品 CRUD（Area = Admin） |

## 5. 設定與機密

- 連線字串在 `appsettings.json`，密碼為**範例佔位字串**；實際密碼放 `.env`（已列入 `.gitignore`）。
- `docker-compose.yml` 從 `.env` 讀取 `MSSQL_SA_PASSWORD`。

## 6. 非功能需求（系統層級）

| 編號 | 需求 | 驗證方式 |
|---|---|---|
| NFR-01 | `dotnet build` 零錯誤、零警告 | 指令檢查 |
| NFR-02 | 所有 POST 表單都有防偽權杖（`[ValidateAntiForgeryToken]`），並使用 `[Bind]` 白名單 | 程式碼審查 |
| NFR-03 | 介面文字、驗證訊息使用繁體中文（台灣用語） | 手動檢查 |
| NFR-04 | 購物車操作只能影響「自己的」購物車明細 | 程式碼審查／手動測試 |
| NFR-05 | 結帳建立訂單與清除購物車在同一個交易內完成 | 程式碼審查 |

## 7. 不在範圍內

會員與登入、金流、物流、庫存扣減、訂單狀態、商品圖片上傳、後台權限、單元測試專案（保持示範精簡）。
