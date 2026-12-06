# SDD 各步驟使用的提示詞（Prompts）

> 這份文件記錄「從需求到程式」每一步交給 AI（GitHub Copilot Chat／Agent Mode）的提示詞。
> 重點觀察：**每一步的輸入，都是上一步的輸出**；人只做審查與決策，不直接改 AI 產出的程式。
> 提示詞中的 `#file:` 是 Copilot Chat 引用檔案的寫法；用 Agent Mode 時也可以直接把檔案加入對話內容。

## 流程總覽

```mermaid
flowchart LR
    R[01 原始需求] -->|Step 1| SS[02 系統規格]
    R -->|Step 2| FS[03 功能規格]
    SS --> FS
    FS -->|Step 3| DM[04 資料模型]
    FS --> T[05 任務分解]
    DM -->|Step 4| T
    T -->|Step 5| CODE[實作 T01~T09]
    CODE -->|Step 6| V[建置與測試]
```

每一步結束後的「人工檢查點」：

| 步驟 | 檢查什麼 |
|---|---|
| Step 1–2 | 範圍有沒有膨脹？「不在範圍內」寫清楚了嗎？模糊之處有沒有決議？ |
| Step 3 | 實體、欄位限制、刪除行為是否符合商業邏輯？（例如訂單快照） |
| Step 4 | 每個任務都能獨立驗證嗎？有沒有漏掉規格項目？ |
| Step 5 | 每次只做一個任務；做完 `dotnet build` 再進下一個 |

---

## Step 0　準備共用規範（只做一次）

先把團隊規範放進 `.github/copilot-instructions.md`（內容見該檔），之後每一次對話 Copilot 都會自動遵守。

```text
請閱讀 #file:.github/copilot-instructions.md 與 #file:docs/sdd/00-spec-template.md，
之後所有規格都要使用這份範本的章節，所有程式都要遵守這份規範。
如果規範之間有衝突或不清楚的地方，先問我，不要自己決定。
```

## Step 1　需求 → 系統規格

```text
你是資深系統分析師。請閱讀 #file:docs/sdd/01-requirement.md（客戶的原始需求），
依照 #file:docs/sdd/00-spec-template.md 的精神，產出「系統規格」並存成 docs/sdd/02-system-spec.md。

內容必須包含：目標與範圍、技術堆疊、分層架構（附 mermaid 圖）、路由設計、設定與機密處理、
系統層級的非功能需求（要可驗證）、不在範圍內。

限制：
- 技術堆疊固定為 ASP.NET Core MVC（.NET 10）、EF Core 10 + SQL Server、預設 Bootstrap，不使用登入機制。
- 需求裡模糊的地方，請列出來並給「建議決議」，我確認後再寫進規格。
- 全部使用繁體中文（台灣用語）。
```

人工回覆（確認決議）：

```text
決議如下：1) 示範版沒有登入，訂單列表顯示全部訂單；2) 「下架」先做成刪除，但歷史訂單要保留商品名稱與單價；
3) 庫存只顯示、不扣減；4) 訂單狀態先不做。請更新規格並把這些寫進「不在範圍內」與「待確認事項」。
```

## Step 2　需求 + 系統規格 → 功能規格

```text
請閱讀 #file:docs/sdd/01-requirement.md 與 #file:docs/sdd/02-system-spec.md，
依照 #file:docs/sdd/00-spec-template.md 撰寫功能規格，存成 docs/sdd/03-feature-spec.md。

要求：
1. 先列使用者故事（US-xx），再拆成功能（F-xx），每個功能都要對應到使用者故事。
2. 每個功能寫清楚：輸入、處理規則（含數值範圍與上限）、輸出／畫面、錯誤情境。
3. 驗收條件使用 Given / When / Then，每個功能至少一個情境，並給編號（AC-xx）。
   請特別涵蓋：重複加入同一商品、數量小於 1、空購物車結帳、欄位驗證失敗、
   刪除已被下單的商品、不能操作別人的購物車。
4. 「不在範圍內」要明確列出：會員、金流、物流、庫存扣減、訂單狀態、搜尋與分類篩選。
5. 不要寫任何程式碼。
```

## Step 3　功能規格 → 資料模型

```text
請閱讀 #file:docs/sdd/03-feature-spec.md，設計資料模型並存成 docs/sdd/04-data-model.md。

要求：
- 先給一張 mermaid erDiagram，再逐一說明每個實體的欄位（型別、必填、長度／範圍、用途）。
- 金額一律使用 int（新台幣整數元）。
- 明確寫出每條關聯的刪除行為與原因。特別注意：商品被刪除後，歷史訂單必須仍然正確，
  請設計「快照」欄位並說明理由。
- 購物車同一商品只能有一筆明細，請設計對應的唯一索引。
- 最後列出「之後擴充時資料模型需要改哪裡」。
- 欄位限制必須和功能規格一致；如果發現功能規格有矛盾，先指出來。
```

## Step 4　規格 → 任務分解

```text
請閱讀 #file:docs/sdd/02-system-spec.md、#file:docs/sdd/03-feature-spec.md、#file:docs/sdd/04-data-model.md，
拆成可以逐項實作的任務清單，存成 docs/sdd/05-tasks.md。

要求：
- 任務編號 T01、T02……，順序要符合相依關係（先骨架、資料模型、Migration，再功能）。
- 每個任務要寫：對應的規格項目（F-xx、AC-xx、NFR-xx）、勾選清單（- [ ]）、預計產生或修改的檔案路徑。
- 每個任務要小到可以在一次對話內完成，並且完成後可以用 dotnet build 或手動操作驗證。
- 最後加一個「建置與煙霧測試」任務，和一個「文件」任務。
```

## Step 5　逐一實作（Agent Mode）

每個任務用同一個模板，只替換任務編號。**一次只做一個任務**，做完 `dotnet build` 通過再勾選、再進下一個。

通用模板：

```text
請依照 #file:docs/sdd/05-tasks.md 的 T0X 實作。
實作前先閱讀 #file:docs/sdd/03-feature-spec.md 與 #file:docs/sdd/04-data-model.md 中對應的項目，
並遵守 #file:.github/copilot-instructions.md。

完成後請：
1. 執行 dotnet build，確認 0 錯誤、0 警告；
2. 列出你新增或修改的檔案，對照任務裡的「產出檔案」是否一致；
3. 如果你發現規格有不合理或不夠明確的地方，不要自行決定，請停下來告訴我；
4. 把完成的項目在 05-tasks.md 勾選起來。
```

各任務的補充指示（接在模板後面）：

| 任務 | 補充提示詞 |
|---|---|
| T01 | `專案放在 src/ShoppingDemo/，EF Core 套件固定 10.0.15；dotnet-ef 用 local tool；密碼只能放 .env.example 的佔位值。` |
| T02 | `驗證訊息用繁體中文；Cart 與 Order 的合計用計算屬性或建立時計算，不要重複存在資料庫（Order.TotalAmount 是下單當下的快照，例外）。` |
| T03 | `使用 dotnet tool run dotnet-ef migrations add InitialCreate，不要手動修改產生的 Migration。` |
| T04 | `商品卡片要有「加入購物車」表單（POST、防偽權杖）。` |
| T05 | `放在 Areas/Admin，路由 /Admin/Products；Create／Edit 使用 [Bind] 白名單；刪除頁要說明對訂單與購物車的影響。` |
| T06 | `購物車邏輯寫在 Services/CartService.cs，不要寫在 Controller；所有項目操作都要限定在目前 Session 的購物車內（NFR-04）。導覽列要有數量徽章。` |
| T07 | `建立訂單的邏輯寫在 Services/OrderService.cs；建立訂單、複製快照、刪除購物車必須在同一次 SaveChanges 完成（NFR-05）。` |
| T08 | `導覽列加入「後台商品管理」與購物車徽章；錯誤頁改成繁體中文。` |

## Step 6　驗證與回頭修規格

```text
請依照 #file:docs/sdd/03-feature-spec.md 的驗收條件 AC-01 ~ AC-13，檢查目前的程式碼：
逐條說明「哪個檔案的哪段程式」滿足它；找不到對應實作的，請列出來，不要直接修改。
另外檢查 #file:docs/sdd/05-tasks.md 所列的產出檔案是否都存在。
```

> 若驗證時發現行為與規格不一致，**先修規格（說明為什麼要改），再重新跑 Step 5 的對應任務**，
> 而不是直接要求 AI「幫我改一下程式」。這樣規格才會永遠和程式碼一致。

## 附：讓學員自己做的時候（工作坊後半場）

學員拿 `00-spec-template.md` 填一份自己的需求，依 Step 1 → Step 5 的順序走一遍即可。
建議先從 README 裡的三個 Agent Mode 練習開始：每個練習都是「先改規格、再讓 AI 實作」。
