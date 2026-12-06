# 04 資料模型（Data Model）

> 依據：`03-feature-spec.md`　版本：v1.0　對應程式：`src/ShoppingDemo/Models/`、`Data/AppDbContext.cs`

## 1. ER 圖

```mermaid
erDiagram
    Product ||--o{ CartItem : "被加入"
    Cart ||--o{ CartItem : "包含"
    Order ||--|{ OrderItem : "包含"
    Product |o--o{ OrderItem : "來源（可為 NULL）"

    Product {
        int Id PK
        string Name "必填 ≤100"
        string Category "必填 ≤50"
        string Description "選填 ≤1000"
        int Price "1~1,000,000 新台幣整數元"
        int Stock "0~9,999 僅顯示"
    }
    Cart {
        int Id PK
        datetime CreatedAt
    }
    CartItem {
        int Id PK
        int CartId FK
        int ProductId FK
        int Quantity "1~99"
    }
    Order {
        int Id PK
        string CustomerName "必填 ≤50"
        string Phone "必填 ≤20"
        string Address "必填 ≤200"
        datetime CreatedAt
        int TotalAmount "下單當下快照"
    }
    OrderItem {
        int Id PK
        int OrderId FK
        int ProductId FK "可為 NULL"
        string ProductName "快照"
        int UnitPrice "快照"
        int Quantity
    }
```

## 2. 實體說明

### Product（商品）— 對應 F-01、F-02、F-03

| 欄位 | 型別 | 必填 | 限制 | 說明 |
|---|---|---|---|---|
| Id | int | ✔ | PK、自動遞增 | |
| Name | string | ✔ | ≤ 100 | 商品名稱 |
| Category | string | ✔ | ≤ 50 | 分類（文字，先不另建分類表） |
| Description | string? | | ≤ 1000 | 商品說明 |
| Price | int | ✔ | 1–1,000,000 | 單價，新台幣整數元 |
| Stock | int | ✔ | 0–9,999 | 庫存；**目前只顯示，不檢查也不扣減** |

### Cart（購物車）— 對應 F-04、F-05

| 欄位 | 型別 | 說明 |
|---|---|---|
| Id | int | PK；同時是存在 Session 裡的「購物車編號」 |
| CreatedAt | DateTime | 建立時間 |
| Items | List&lt;CartItem&gt; | 明細 |
| TotalAmount、TotalQuantity | 計算屬性 | 不存資料庫，由明細計算 |

### CartItem（購物車明細）

| 欄位 | 型別 | 說明 |
|---|---|---|
| Id | int | PK |
| CartId | int | FK → Cart，刪除購物車時一併刪除 |
| ProductId | int | FK → Product，刪除商品時一併刪除（從購物車移除） |
| Quantity | int | 1–99 |
| Subtotal | 計算屬性 | 目前單價 × 數量 |

**唯一索引**：`(CartId, ProductId)`，同一台購物車同一商品只有一筆，再加入時累加數量。

### Order（訂單）— 對應 F-06、F-07、F-08

| 欄位 | 型別 | 必填 | 限制 | 說明 |
|---|---|---|---|---|
| Id | int | ✔ | PK | 顯示為「訂單 #Id」 |
| CustomerName | string | ✔ | ≤ 50 | 收件人 |
| Phone | string | ✔ | ≤ 20 | 聯絡電話 |
| Address | string | ✔ | ≤ 200 | 收件地址 |
| CreatedAt | DateTime | ✔ | | 下單時間（本機時間） |
| TotalAmount | int | ✔ | | 總金額；下單當下計算後存入，不再隨商品價格變動 |

### OrderItem（訂單明細）

| 欄位 | 型別 | 說明 |
|---|---|---|
| Id | int | PK |
| OrderId | int | FK → Order，刪除訂單時一併刪除 |
| ProductId | int? | FK → Product，**刪除商品時設為 NULL**（訂單保留） |
| ProductName | string | 下單當下的商品名稱（快照） |
| UnitPrice | int | 下單當下的單價（快照） |
| Quantity | int | 數量 |
| Subtotal | 計算屬性 | UnitPrice × Quantity |

## 3. 關聯與刪除行為

| 關聯 | 刪除行為 | 原因 |
|---|---|---|
| Cart → CartItem | Cascade | 購物車不存在，明細就沒意義 |
| Product → CartItem | Cascade | 商品被刪除，購物車內的該項目一併移除 |
| Order → OrderItem | Cascade | 同上 |
| Product → OrderItem | **Set Null** | 歷史訂單不能因為商品下架而消失或壞掉 |

## 4. 為什麼訂單要存「快照」

商品名稱與價格會被店主修改或刪除。訂單明細若只存 ProductId，之後再看舊訂單就會看到錯的金額。
因此 OrderItem 複製了 `ProductName` 與 `UnitPrice`，Order 也存 `TotalAmount`（對應驗收條件 AC-05、AC-10）。

## 5. 種子資料

10 項繁體中文商品，分為四個分類：3C 配件（3）、居家生活（3）、美食伴手禮（2）、服飾配件（2），價格 320–2,490 元，庫存 30–120。
種子資料寫在 `AppDbContext.OnModelCreating` 的 `HasData`，隨 Migration `InitialCreate` 寫入資料庫。

## 6. 之後擴充時要改這裡的地方（工作坊練習預告）

| 練習 | 需要的資料模型變更 |
|---|---|
| 商品搜尋與分類篩選 | 不需要變更（`Category` 已存在）；可考慮對 `Name`、`Category` 加索引 |
| 結帳檢查與扣減庫存 | 不需要新欄位（`Stock` 已存在）；需處理併發（例如 RowVersion） |
| 訂單狀態流程 | `Order` 新增 `Status`（列舉）與狀態變更時間；新增 Migration |
