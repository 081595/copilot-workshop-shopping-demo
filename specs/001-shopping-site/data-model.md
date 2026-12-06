# Data Model: 購物網站（免註冊下單）

**Feature**: `001-shopping-site` | **Date**: 2026-12-06 | **Spec**: [spec.md](spec.md)
**對應程式**: `src/ShoppingDemo/Models/`、`src/ShoppingDemo/Data/AppDbContext.cs`

## ER 圖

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
        int Price "1~1000000 新台幣整數元"
        int Stock "0~9999 僅顯示"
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

## Entities

### Product（商品）— FR-001、FR-002、FR-015、FR-018

| 欄位 | 型別 | 必填 | 驗證 | 說明 |
|---|---|---|---|---|
| Id | int | ✔ | PK、自動遞增 | |
| Name | string | ✔ | ≤ 100 | 商品名稱 |
| Category | string | ✔ | ≤ 50 | 分類（文字，不另建分類表） |
| Description | string? | | ≤ 1000 | 商品說明 |
| Price | int | ✔ | 1–1,000,000 | 單價（新台幣整數元） |
| Stock | int | ✔ | 0–9,999 | 庫存；本版只顯示，不檢查、不扣減 |

### Cart（購物車）— FR-003、FR-005、FR-008

| 欄位 | 型別 | 說明 |
|---|---|---|
| Id | int | PK；同時是存在 Session 的「購物車編號」 |
| CreatedAt | DateTime | 建立時間 |
| Items | List&lt;CartItem&gt; | 明細 |
| TotalAmount、TotalQuantity | 計算屬性 | 不存資料庫，由明細計算 |

### CartItem（購物車項目）— FR-004、FR-006、FR-007

| 欄位 | 型別 | 說明 |
|---|---|---|
| Id | int | PK |
| CartId | int | FK → Cart |
| ProductId | int | FK → Product |
| Quantity | int | 1–99 |
| Subtotal | 計算屬性 | 目前單價 × 數量 |

**唯一索引**：`(CartId, ProductId)`——同一台購物車同一商品只有一筆，再加入就累加（FR-004）。

### Order（訂單）— FR-010、FR-012、FR-013、FR-014

| 欄位 | 型別 | 必填 | 驗證 | 說明 |
|---|---|---|---|---|
| Id | int | ✔ | PK | 顯示為「訂單 #Id」 |
| CustomerName | string | ✔ | ≤ 50 | 收件人 |
| Phone | string | ✔ | ≤ 20 | 聯絡電話（表單端驗證 8–15 碼） |
| Address | string | ✔ | ≤ 200 | 收件地址 |
| CreatedAt | DateTime | ✔ | | 下單時間（伺服器本機時間） |
| TotalAmount | int | ✔ | | 訂單總額，下單當下計算並存入 |

### OrderItem（訂單項目）— FR-012、FR-016

| 欄位 | 型別 | 說明 |
|---|---|---|
| Id | int | PK |
| OrderId | int | FK → Order |
| ProductId | int? | FK → Product；商品刪除後為 NULL |
| ProductName | string | 下單當下的商品名稱（快照） |
| UnitPrice | int | 下單當下的單價（快照） |
| Quantity | int | 數量 |
| Subtotal | 計算屬性 | UnitPrice × Quantity |

## Relationships 與刪除行為

| 關聯 | 刪除行為 | 對應需求 |
|---|---|---|
| Cart → CartItem | Cascade | 結帳後刪除購物車時明細一併刪除（FR-012） |
| Product → CartItem | Cascade | 刪除商品時從所有購物車移除（FR-016） |
| Order → OrderItem | Cascade | 訂單與明細同生共死 |
| Product → OrderItem | **Set Null** | 刪除商品後歷史訂單仍保留（FR-016、SC-003） |

## State Transitions

本版沒有訂單狀態。購物車的生命週期：

```text
（不存在）--首次加入商品--> 使用中 --結帳成功--> （刪除）
                              └--Session 過期--> 失去關聯（不再顯示給顧客）
```

## Seed Data

10 項繁體中文商品（Id 1–10）：3C 配件 3 項、居家生活 3 項、美食伴手禮 2 項、服飾配件 2 項；價格 NT$ 320–2,490，庫存 30–120。
寫在 `AppDbContext.OnModelCreating` 的 `HasData`，隨 `InitialCreate` Migration 寫入資料庫。

## 後續功能預留（不屬於 001）

| 後續功能 | 預期的資料模型變更 |
|---|---|
| 商品搜尋與分類篩選 | 不需新欄位（`Category` 已存在） |
| 結帳檢查與扣減庫存 | 不需新欄位（`Stock` 已存在）；需處理併發（例如 RowVersion） |
| 訂單狀態流程 | `Order` 新增 `Status`（列舉）與對應 Migration |
