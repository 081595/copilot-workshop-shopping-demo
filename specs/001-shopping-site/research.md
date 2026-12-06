# Phase 0 Research: 購物網站（免註冊下單）

**Feature**: `001-shopping-site` | **Date**: 2026-12-06

Technical Context 中沒有遺留 NEEDS CLARIFICATION；以下記錄影響設計的關鍵決策。

## 決策 1：沒有登入時，如何辨識「這位顧客的購物車」

- **Decision**: 購物車存在資料庫（Cart / CartItem），瀏覽器的 Session 只記住「購物車編號」。
- **Rationale**: 購物車內容需要與商品、訂單一起維護與查詢；只把編號放在 Session，Session 資料極小，應用程式重啟後也不會因記憶體消失而丟失購物車內容（只會失去「這台購物車是我的」的關聯）。符合 FR-008、FR-012（結帳可在同一交易內處理購物車）。
- **Alternatives considered**:
  - 整台購物車存在 Session／Cookie：實作最簡單，但不符合 spec 的 Cart／CartItem 資料模型，也不利於統計與擴充。
  - 要求登入後再建立購物車：違反「免註冊」。

## 決策 2：金額型別

- **Decision**: 金額一律使用 `int`（新台幣整數元）。
- **Rationale**: 新台幣沒有小數；避免 decimal 在 SQL Server 與 SQLite 之間的差異，也讓合計、`Sum` 查詢更單純（FR-017、Constitution IV）。
- **Alternatives considered**: `decimal(18,2)`：通用但此情境無需要，且增加格式化與驗證負擔。

## 決策 3：訂單明細的「快照」

- **Decision**: OrderItem 複製 `ProductName`、`UnitPrice`；Order 存 `TotalAmount`；OrderItem.ProductId 可為 NULL，刪除商品時設為 NULL。
- **Rationale**: 滿足 FR-012、FR-016、SC-003：商品之後被改價或刪除，歷史訂單仍正確。
- **Alternatives considered**: 只存 ProductId 並即時 JOIN：舊訂單金額會隨商品改價而變；商品刪除時需要禁止刪除或軟刪除，與「店主能自行下架」的需求衝突。

## 決策 4：刪除商品的行為

- **Decision**: 做實體刪除；購物車項目級聯刪除、訂單項目設為 NULL。
- **Rationale**: Clarification 已決議「先做刪除」；實作最簡單。
- **Alternatives considered**: 軟刪除（IsActive 旗標）：更貼近「下架」，但需處理所有查詢的過濾；列入後續功能。

## 決策 5：後台放在哪裡

- **Decision**: 使用 ASP.NET Core MVC 的 Area（`Areas/Admin`），路徑 `/Admin/Products`。
- **Rationale**: 與前台 `ProductsController`（唯讀）分開，避免一個 Controller 混合顧客與店主功能；之後加權限時可直接套用在整個 Area。
- **Alternatives considered**: 同一個 Controller 加 `[Admin]` 動作：職責混雜，日後授權設定較難。

## 決策 6：商業規則放哪一層

- **Decision**: 新增 `Services/CartService`、`Services/OrderService`；單純查詢仍由 Controller 使用 `AppDbContext`。
- **Rationale**: 購物車累加、數量上限、限定自己的購物車、結帳建單屬於多實體規則，集中審查（Constitution II）。
- **Alternatives considered**: 全放 Controller：程式短但規則分散；全面採用 Repository：此規模過度設計。

## 決策 7：開發與測試資料庫

- **Decision**: 以 Docker Compose 的 SQL Server 2022 作為標準環境；`.env` 放 SA 密碼，repo 只提供 `.env.example`。
- **Rationale**: 學員不需安裝 SQL Server；密碼不進版本控制（Constitution III）。
- **Alternatives considered**: LocalDB：只支援 Windows；SQLite：與正式環境不同，只用於煙霧測試的拋棄式副本，不納入專案。

## 決策 8：中文輸出編碼

- **Decision**: 在 `Program.cs` 設定 `AddWebEncoders`，允許所有 Unicode 範圍。
- **Rationale**: Razor 預設會把中文轉成 `&#x…;`，瀏覽器顯示正常但原始碼難讀、自動化測試難以比對。

## 決策 9：測試策略

- **Decision**: 本版不建立測試專案；以規格的 Acceptance Scenarios 與 `quickstart.md` 的手動驗證為準，並用一次性的 SQLite 副本做煙霧測試。
- **Rationale**: 示範專案保持精簡（Constitution V）；spec 沒有要求自動化測試。
- **Alternatives considered**: xUnit 測試專案：價值高，列為學員課後練習。
