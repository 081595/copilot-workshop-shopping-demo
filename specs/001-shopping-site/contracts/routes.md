# Contract: HTTP 路由與表單（購物網站）

**Feature**: `001-shopping-site` | **Spec**: [../spec.md](../spec.md)

本專案的對外介面是瀏覽器可存取的頁面與表單。所有 POST 皆需防偽權杖（`__RequestVerificationToken`，由表單自動帶入）。

## 前台

| 方法 | 路徑 | 說明 | 成功 | 錯誤 | 對應需求 |
|---|---|---|---|---|---|
| GET | `/` | 首頁（最新上架 4 項） | 200 | — | FR-001 |
| GET | `/Products` | 商品列表 | 200 | — | FR-001 |
| GET | `/Products/Details/{id}` | 商品詳情 | 200 | 404 | FR-002 |
| GET | `/Cart` | 購物車 | 200（空車顯示提示） | — | FR-005 |
| POST | `/Cart/Add` | 加入購物車 | 302 → `/Cart` | 404（商品不存在） | FR-003、FR-004 |
| POST | `/Cart/Update` | 修改數量 | 302 → `/Cart` | — | FR-006 |
| POST | `/Cart/Remove` | 移除項目 | 302 → `/Cart` | — | FR-007 |
| GET | `/Orders/Checkout` | 結帳頁 | 200 | 302 → `/Cart`（空車） | FR-011 |
| POST | `/Orders/Checkout` | 送出訂單 | 302 → `/Orders/Details/{id}` | 200 重新顯示表單與驗證訊息；302 → `/Cart`（空車） | FR-010、FR-012 |
| GET | `/Orders` | 訂單列表 | 200 | — | FR-013 |
| GET | `/Orders/Details/{id}` | 訂單詳情 | 200 | 404 | FR-014 |

### 表單欄位

**POST `/Cart/Add`**：`productId`（int，必填）、`quantity`（int，預設 1；伺服器限制為 1–99）

**POST `/Cart/Update`**：`itemId`（int）、`quantity`（int；小於 1 視同移除；只會作用於目前購物車內的項目）

**POST `/Cart/Remove`**：`itemId`（int；只會作用於目前購物車內的項目）

**POST `/Orders/Checkout`**：

| 欄位 | 規則 | 錯誤訊息 |
|---|---|---|
| `CustomerName` | 必填、≤ 50 字 | 請輸入收件人姓名／姓名不可超過 50 字 |
| `Phone` | 必填、`^[0-9\-+ ]{8,15}$` | 請輸入聯絡電話／電話格式不正確（8–15 碼數字） |
| `Address` | 必填、≤ 200 字 | 請輸入收件地址／地址不可超過 200 字 |

## 後台（Area = Admin）

| 方法 | 路徑 | 說明 | 成功 | 錯誤 | 對應需求 |
|---|---|---|---|---|---|
| GET | `/Admin/Products` | 商品管理列表 | 200 | — | FR-015 |
| GET | `/Admin/Products/Create` | 新增表單 | 200 | — | FR-015 |
| POST | `/Admin/Products/Create` | 新增 | 302 → 列表 | 200 顯示驗證訊息 | FR-015 |
| GET | `/Admin/Products/Edit/{id}` | 編輯表單 | 200 | 404 | FR-015 |
| POST | `/Admin/Products/Edit/{id}` | 儲存 | 302 → 列表 | 200 顯示驗證訊息；404 | FR-015 |
| GET | `/Admin/Products/Delete/{id}` | 刪除確認 | 200 | 404 | FR-016 |
| POST | `/Admin/Products/Delete/{id}` | 刪除 | 302 → 列表 | — | FR-016 |

**商品表單欄位**：`Name`（必填 ≤ 100）、`Category`（必填 ≤ 50）、`Description`（選填 ≤ 1000）、`Price`（1–1,000,000）、`Stock`（0–9,999）；
訊息範例：「請輸入商品名稱」「單價需介於 1 到 1,000,000 元」。

## 共通行為

- 成功訊息以一次性訊息（TempData）顯示在下一個頁面頂端：「已加入購物車」「訂單已成立，感謝您的購買！」「已新增／更新／刪除商品「…」」。
- 所有金額顯示為 `NT$ 1,290`。
- 示範版沒有登入：`/Orders` 與 `/Admin/*` 對所有人開放（見 spec Assumptions）。
