# Quickstart: 驗證購物網站

**Feature**: `001-shopping-site` | **Spec**: [spec.md](spec.md)

這份是「跑得起來、驗得出來」的操作指南：依序完成就能對照 spec 的 Acceptance Scenarios。

## 前置條件

- .NET SDK 10.0、Docker Desktop（或自備 SQL Server 2019 以上）、Git
- 已取得專案並位於 repo 根目錄

## 啟動

```bash
cp .env.example .env                      # 編輯 .env，MSSQL_SA_PASSWORD 改成你自己的密碼
docker compose up -d
# 將 src/ShoppingDemo/appsettings.json 連線字串中的 Password 改成同一組密碼
dotnet tool restore
cd src/ShoppingDemo
dotnet tool run dotnet-ef database update
dotnet run --launch-profile http          # http://localhost:5259
```

預期：`database update` 成功；網站啟動並監聽 `http://localhost:5259`。

## 驗證情境

| # | 操作 | 預期結果 | 對應 |
|---|---|---|---|
| 1 | 開啟 `/Products` | 10 張商品卡片，有分類、名稱、說明、NT$ 單價與庫存 | US1-1 |
| 2 | 點「詳情」；再開 `/Products/Details/999` | 看到詳情；後者為 404 | US1-2、US1-3 |
| 3 | 對「機械式鍵盤（青軸）」加入 2 件，再加入 1 件 | 購物車只有一筆，數量 3；導覽列徽章 3 | US2-1、US2-2 |
| 4 | 加入「USB-C 65W 快速充電器」，把數量改成 5 | 小計 NT$ 4,450 | US2-3 |
| 5 | 把某項數量改成 0；再按另一項的「移除」 | 兩項都消失；空車顯示提示 | US2-4、US2-5、US2-7 |
| 6 | 用另一個瀏覽器（或無痕視窗）加入商品，確認兩邊購物車互不影響 | 購物車彼此獨立 | US2-6 |
| 7 | 購物車有商品時前往結帳，姓名空白、電話填「abc」送出 | 顯示「請輸入收件人姓名」「電話格式不正確」，購物車不變 | US3-2 |
| 8 | 填入有效資料送出 | 轉到訂單詳情，顯示「訂單已成立」；金額與明細正確；購物車已清空 | US3-1 |
| 9 | 空購物車時開啟 `/Orders/Checkout` | 被帶回 `/Cart` | US3-3 |
| 10 | 開啟 `/Orders`，點進剛成立的訂單 | 新的在前；詳情有收件資料、明細與合計 | US4-1、US4-2 |
| 11 | 後台 `/Admin/Products` 新增「測試商品」，再送一次名稱空白、單價 0 的表單 | 新增成功並顯示成功訊息；後者顯示驗證訊息 | US5-1、US5-2 |
| 12 | 修改「測試商品」單價，回前台確認 | 前台顯示新單價 | US5-3 |
| 13 | 刪除剛才下過單的商品，再看該訂單與購物車 | 訂單仍顯示當時名稱與單價；購物車中該商品消失 | US3-4、US5-4、US5-5 |

## 清理

```bash
docker compose down        # 停止（保留資料）；加 -v 會清空資料庫
```

## 驗證紀錄

- ✅ `dotnet build`：0 錯誤、0 警告
- ✅ 情境 1–13：以 SQLite 拋棄式副本、用兩組獨立 Cookie 模擬兩位顧客的 HTTP 煙霧測試通過（含：數量改 0 移除、數量上限 99、無法移除或修改他人購物車項目；測試用副本已刪除）
- ⚠️ **尚未在真實 SQL Server 上執行**（製作環境沒有 Docker）；請在有 Docker 的電腦完整跑一次
