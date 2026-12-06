# Spec Kit 提示詞範本：網購系統（可直接複製修改）

> 對應本 repo 已安裝的 [GitHub Spec Kit](https://github.com/github/spec-kit) **1.4.8**（`specify init --here --integration copilot`，2026-12-06）。
> **這份是「沒想法時可以提供什麼資訊」的範本**：每個步驟都有可複製的提示詞，改成你的需求再貼進 Copilot Chat。
> **分支說明**：`main`／`start` 是**乾淨的起始專案**（只有 Spec Kit 設定、UI 範本與文件，`src/` 是空的 MVC 骨架，沒有 `specs/`）；完成版的**參考實作**在 `demo-complete` 分支（含 `specs/001-shopping-site/` 與完整的 `src/ShoppingDemo/`，已套用 Material Dashboard PRO）。
> 想知道 Copilot 會產生什麼、移到下一步前要檢查什麼，請改看 [speckit-walkthrough.md](speckit-walkthrough.md)；想看進度請執行 `python docs/speckit-progress.py`。

## 這份文件怎麼用

1. 在 repo 根目錄執行 `python docs/speckit-progress.py`，確認自己目前走到哪一步。
2. 打開對應章節，把「可複製修改的提示詞」整段複製到 **VS Code 的 Copilot Chat（Agent 模式）**——不是終端機。
3. 把括號或示例裡的內容改成你的想法；沒想法就先用範例原文，再依 Copilot 的提問微調。
4. **一次只下一個指令**，產出檢查沒問題再進下一步。不滿意就在同一個對話裡請它改，或手動編輯檔案；檔案才是真相來源。
5. 本 repo 已經初始化過 Spec Kit（`.specify/`、`.github/skills/` 都在），不必再執行 `specify init`。

**指令寫法**：官方文件寫成 `/speckit.specify`（有點）；**GitHub Copilot 預設使用 skills，實際輸入是 `/speckit-specify`（連字號）**。本文件一律用連字號。若連字號沒反應，再試有點的寫法。

**規格與技術要分開寫**（好習慣，也是 `/speckit-analyze` 會檢查的重點）：

| 放這裡 | 寫什麼 | 不要寫什麼 |
|---|---|---|
| `/speckit-specify`、`/speckit-clarify`（spec） | **做什麼、為什麼**：使用者、功能、驗收條件、不在範圍內 | 程式語言、框架、資料庫、UI 套件名稱 |
| `/speckit-constitution`、`/speckit-plan` | **怎麼做、長期原則**：技術堆疊、專案慣例、品質關卡 | 把整份功能規格重寫一遍 |

因此「前端用 Material Dashboard Pro、後端用 ASP.NET Core MVC + MSSQL」這類話，請放在 **constitution / plan**，不要寫進 specify 的提示詞。

**樣式套件路徑**：建前端時必須使用 `frontend-template/material-dashboard-pro/`（Material Dashboard Pro）。coding agent 只要在 constitution 或 plan 讀到這條，就應自動套用，**不得另外引入其他 UI 框架或樣式庫**。本 repo 已內建這個目錄（見其 `README.md`），網站以 `/mdp/` 路徑提供範本的 CSS／JS（`Program.cs` 已設定好），`_Layout.cshtml`（起始骨架已先引用 CSS／JS；`demo-complete` 有完整版面）以 `~/mdp/css/material-dashboard.min.css` 這類路徑引用；`.specify/memory/constitution.md` 的原則 VII 已寫成正式規則，你的 constitution 提示詞可以照這條改寫。

## 流程一覽

本 repo 的完整指令鏈（與 `.specify/memory/constitution.md`、`.github/copilot-instructions.md` 一致；步驟 5 為選擇性）：

| 步驟 | 指令 | 產出落點 |
|---|---|---|
| 0 | 環境確認 | `.specify/`、`.github/skills/` |
| 1 | `/speckit-constitution` | `.specify/memory/constitution.md`（通常每個專案做一次） |
| 2 | `/speckit-specify` | `specs/<編號>-<名稱>/spec.md`、`checklists/requirements.md` |
| 3 | `/speckit-clarify` | 更新 `spec.md`（`## Clarifications`） |
| 4 | `/speckit-plan` | 同功能資料夾的 `plan.md`、`research.md`、`data-model.md`、`quickstart.md`、`contracts/` |
| 5 | `/speckit-checklist`（選擇性） | `checklists/<主題>.md` |
| 6 | `/speckit-tasks` | `tasks.md` |
| 7 | `/speckit-analyze` | 唯讀報告（不產生檔案） |
| 8 | `/speckit-implement` | 程式碼；`tasks.md` 逐項打勾 |
| 9 | `/speckit-converge` | 回報 `Converged`，或在 `tasks.md` 追加任務 |

```mermaid
flowchart LR
    C[1 constitution<br/>專案原則] --> S[2 specify<br/>做什麼 / 為什麼]
    S --> Q[3 clarify<br/>釐清模糊處]
    Q --> P[4 plan<br/>怎麼做]
    P --> K[5 checklist<br/>選擇性]
    K --> T[6 tasks<br/>任務清單]
    T --> A[7 analyze<br/>一致性檢查]
    A --> I[8 implement<br/>實作]
    I --> V[9 converge<br/>收斂檢查]
    V -->|有追加任務| I
```

`constitution` 通常整個專案只訂一次；之後每個新功能重複：specify → clarify → plan → tasks → analyze → implement → converge。完成品在 `demo-complete` 分支的 `specs/001-shopping-site/`（`main`／`start` 沒有，請自己產生）。

---

## 步驟 0　環境確認

### 目前走到哪個 step

- **步驟**：0（尚未下 Spec Kit 指令）
- **指令**：無（終端機與編輯器準備）
- **產出**：確認工具可用；進度工具的步驟 0 顯示完成
- **檔案落點**：應已存在 `.specify/`、`.github/skills/speckit-*/`（本 repo 已初始化）

### 這個 step 可以提供哪些資訊

這裡還不用描述網購功能。確認：已 clone 本 repo、在 Copilot Chat（Agent 模式）輸入 `/speckit` 看得到 `speckit-constitution`、`speckit-specify` 等指令、`python docs/speckit-progress.py` 跑得動。Windows 若沒有 Git Bash／WSL，請先依 README 把腳本切成 PowerShell（產生的變更不要提交）。

### 可複製修改的提示詞

此步沒有 `/speckit-*` 提示詞。在終端機執行：

```bash
git switch -c workshop/<你的名字>
python docs/speckit-progress.py
```

---

## 步驟 1　`/speckit-constitution`：訂下專案原則

### 目前走到哪個 step

- **步驟**：1
- **指令**：`/speckit-constitution`
- **產出**：把範本佔位換成可檢查的專案原則（MUST／MUST NOT），加上技術限制、開發流程、Governance 與版本號
- **檔案落點**：`.specify/memory/constitution.md`（專案級，不是某個 `specs/…` 資料夾）

> 本 repo 已有 Version 1.0.0 的 constitution。原則要改（例如前端改為必須使用 Material Dashboard Pro）才需要再跑一次；只是加新功能時，從步驟 2 開始即可。

### 這個 step 可以提供哪些網購系統資訊

適合寫**長期不變的慣例與技術限制**，例如：

- 規格先於程式；不明確就先釐清，不得自行猜測
- 後端技術：**ASP.NET Core MVC + MSSQL**（SQL Server；開發用 Docker Compose）
- 前端技術：必須使用 `frontend-template/material-dashboard-pro/` 的 Material Dashboard Pro 設計 UI，**不得另外引入其他 UI 框架或樣式庫**
- 分層：Controller 精簡、跨實體規則放 Services、View 不查資料庫
- 安全：POST 防偽權杖與 `[Bind]` 白名單、購物車操作不得越權、密碼不進版本控制
- 資料：只用 EF Core Migration、金額用 int（新台幣整數元）、訂單保存名稱與單價快照
- 介面與文件使用繁體中文（台灣用語）
- 完成標準：`dotnet build` 零錯誤、零警告

不要在這裡寫完整的使用者故事（那是 specify 的事）。

### 可複製修改的提示詞

```text
/speckit-constitution 為這個 ASP.NET Core MVC 購物網站示範專案建立（或更新）原則，全部使用繁體中文（台灣用語）。
請涵蓋：
1) 規格先於程式，不明確就先釐清，不得自行猜測；
2) 分層清楚：Controller 精簡、跨實體的商業規則放 Services、View 不查資料庫；
3) 安全預設：POST 一律防偽權杖與 [Bind] 白名單、購物車操作限定在自己的購物車、密碼不進版本控制；
4) 資料正確：只用 EF Core Migration、金額用 int（新台幣整數元）、訂單保存商品名稱與單價快照、結帳在同一個交易；
5) 前端必須使用 frontend-template/material-dashboard-pro/ 的 Material Dashboard Pro 樣式套件設計 UI；MUST NOT 另外引入其他 UI 框架或樣式庫（例如不要再加 Tailwind、React UI 套件或其他 Dashboard 範本）；NuGet 套件版本固定；
6) 介面與文件使用繁體中文。
技術限制：後端使用 ASP.NET Core MVC + MSSQL（.NET 10、EF Core、SQL Server；開發以 Docker Compose 的 SQL Server 映像為準）。
完成標準：dotnet build 零錯誤、零警告。
若檔案已有原則，請在既有內容上修訂並更新版本號，不要無故刪掉仍適用的條文。
```

---

## 步驟 2　`/speckit-specify`：寫下「做什麼、為什麼」

### 目前走到哪個 step

- **步驟**：2
- **指令**：`/speckit-specify`
- **產出**：使用者故事（含優先順序）、Acceptance Scenarios（Given/When/Then）、Edge Cases、Functional Requirements、Key Entities、Success Criteria、Assumptions；以及規格品質檢查表。規格中最多約 3 個 `[NEEDS CLARIFICATION]`
- **檔案落點**：`specs/<編號>-<名稱>/spec.md`、`specs/<編號>-<名稱>/checklists/requirements.md`（資料夾名稱由 Copilot 依內容命名，以實際為準；本 repo 完成品是 `specs/001-shopping-site/`）

> 預設不會自動建立 Git 分支。想要分支請自己執行，例如 `git switch -c 001-shopping-site`。

### 這個 step 可以提供哪些網購系統資訊

只談**需求與使用者價值**，例如：

- 誰會用：顧客、店主（或你想到的其他角色）
- 要解決什麼問題：例如小店目前用 LINE 接單，訂單常漏、金額要手算
- 核心流程：瀏覽商品、購物車、結帳留下收件資料、店主看訂單、店主維護商品
- 可驗收的條件：寫「數量上限 99」，不要寫「數量要合理」
- 明確的「不在範圍內」：會員、金流、物流……
- 介面語言、金額單位（繁體中文、新台幣整數元）

**不要**在這段提示詞寫 Material Dashboard Pro、ASP.NET、MSSQL、Bootstrap、Session、EF Core——那些留給步驟 1 與 4。

若這是加在既有購物網站上的**新功能**（例如庫存檢查），還要寫：它取代了舊規格的哪一條假設，避免與 `specs/001-shopping-site` 衝突。工作坊功能 002／003 的現成提示詞見 [speckit-walkthrough.md](speckit-walkthrough.md) 附錄 A 與 README 的練習。

### 可複製修改的提示詞

```text
/speckit-specify 小店老闆目前用 LINE 接單，訂單常漏、金額要手算。我們要做一個免註冊的中文購物網站：
顧客可以瀏覽商品並查看價格與介紹；可以把商品放進購物車，修改數量或移除；結帳只需留下收件人姓名、電話、地址，結帳成功後成立訂單。
店主可以看到所有訂單與每張訂單買了什麼，也可以自己新增、修改、刪除商品。
最陽春即可：會員、金流、物流都不在這次範圍。介面全部使用繁體中文，金額為新台幣整數元。
```

---

## 步驟 3　`/speckit-clarify`：把模糊處問清楚

### 目前走到哪個 step

- **步驟**：3
- **指令**：`/speckit-clarify`
- **產出**：一次最多約 5 個問題（通常附建議選項）；你回答後，答案寫回規格並同步修正需求
- **檔案落點**：更新同一個功能的 `spec.md`（新增或擴充 `## Clarifications`），不會另開資料夾

可再執行一次，直到你覺得夠清楚、規格裡沒有剩下 `[NEEDS CLARIFICATION]`。

### 這個 step 可以提供哪些網購系統資訊

適合點名你希望被問清楚的**行為與規則**（仍不要談技術實作），例如：

- 沒有登入時，誰可以看訂單、誰可以進後台
- 商品「下架」是刪除還是隱藏；刪了以後歷史訂單怎麼辦
- 這版要不要做庫存扣減、訂單狀態
- 同一商品重複加入購物車時是累加還是新增一筆；數量上限是多少
- 結帳必填欄位、驗證失敗時要看到什麼

把你比較在意、或指定過程留下標記的地方寫進去；沒想法就用下面範例。

### 可複製修改的提示詞

```text
/speckit-clarify 請特別釐清：沒有登入時誰能看訂單、「下架」要刪除還是隱藏、庫存與訂單狀態這版要不要做、重複加入購物車與數量上限。
```

---

## 步驟 4　`/speckit-plan`：決定「怎麼做」

### 目前走到哪個 step

- **步驟**：4
- **指令**：`/speckit-plan`
- **產出**：技術背景、Constitution Check（逐條對照原則）、專案結構、技術決策、資料模型、路由／表單契約、可執行的驗證步驟
- **檔案落點**（都在 `specs/<編號>-<名稱>/`）：

| 檔案 | 內容 |
|---|---|
| `plan.md` | 摘要、Technical Context、Constitution Check、專案結構、Complexity Tracking |
| `research.md` | 每個技術決策：Decision / Rationale / Alternatives considered |
| `data-model.md` | 實體、欄位、關聯、驗證規則（可含 mermaid ER 圖） |
| `contracts/` | 對外介面契約（本專案通常是 HTTP 路由與表單，例如 `contracts/routes.md`） |
| `quickstart.md` | 可執行的驗證步驟 |

**這一步才談技術。** 前端套件與後端堆疊寫在這裡（以及步驟 1 的 constitution），coding agent 之後實作時會依規格套用。

### 這個 step 可以提供哪些網購系統資訊

適合寫**技術選型與架構約束**，例如：

- 後端：**ASP.NET Core MVC + MSSQL**（標明 .NET 與 EF Core 版本、Docker Compose 映像，若你有指定的話）
- 前端：必須使用 `frontend-template/material-dashboard-pro/`設計前台與後台 UI；不得另外引入其他 UI 框架或樣式庫
- 購物車要存在哪裡（本示範：購物車在資料庫，Session 只記購物車編號）
- 後台用 MVC Area（`/Admin/Products`）
- 商業規則放哪裡（`CartService`、`OrderService`）
- 不做登入、不建立測試專案（若你的範圍如此）
- 請遵守 constitution；若與舊原則衝突（例如舊文仍寫「預設 Bootstrap」，這個 repo 的 constitution 已改為原則 VII），在 Constitution Check / Complexity Tracking 說明，或先回到步驟 1 修訂原則

### 可複製修改的提示詞

```text
/speckit-plan 後端使用 ASP.NET Core MVC（.NET 10）與 EF Core + SQL Server / MSSQL（Docker Compose，映像 mcr.microsoft.com/mssql/server:2022-latest）。
前端必須使用 frontend-template/material-dashboard-pro/ 的 Material Dashboard Pro 樣式套件設計 UI，套用其版面、元件與樣式來實作前台與後台畫面；MUST NOT 另外引入其他 UI 框架或樣式庫。
購物車存在資料庫，用 Session 只記住購物車編號；店主後台使用 MVC Area（/Admin/Products）；
購物車與結帳規則放在 Services（CartService、OrderService）；不做登入、不建立測試專案。請遵守 constitution。
```

---

## 步驟 5　`/speckit-checklist`（選擇性）：幫「需求」做單元測試

### 目前走到哪個 step

- **步驟**：5（可跳過，但 `/speckit-implement` 開始前可能會檢查勾選狀態）
- **指令**：`/speckit-checklist`
- **產出**：針對「需求有沒有寫清楚」的檢查表，不是在測程式能不能跑
- **檔案落點**：`specs/<編號>-<名稱>/checklists/<主題>.md`

### 這個 step 可以提供哪些網購系統資訊

告訴它要聚焦哪個領域的需求品質，例如：購物車與結帳的邊界、表單驗證是否明確、錯誤訊息有沒有定義、售完／數量上限有沒有寫進規格。不要叫它寫「按鈕點了要能加入購物車」這種實作測試項。

### 可複製修改的提示詞

```text
/speckit-checklist 聚焦在購物車與結帳的需求品質：有沒有遺漏邊界情境、驗證規則是否明確、錯誤訊息是否定義、商品售完或數量超過上限時的行為有沒有寫清楚。
```

逐項由**你**判斷並打勾；有缺漏就回到 `/speckit-clarify` 或 `/speckit-specify` 補。

---

## 步驟 6　`/speckit-tasks`：拆成可執行的任務

### 目前走到哪個 step

- **步驟**：6
- **指令**：`/speckit-tasks`
- **產出**：依階段分組的任務清單：Setup、Foundational，然後每個使用者故事一個 Phase（含 Checkpoint），最後 Polish。格式如 `- [ ] T017 [P] [US2] 說明與檔案路徑`
- **檔案落點**：`specs/<編號>-<名稱>/tasks.md`

只輸入指令也可以；若你有偏好，可以補充「任務要連到檔案路徑、View 必須套用指定樣式套件」等約束。

### 這個 step 可以提供哪些網購系統資訊

通常不必再描述一遍功能。可以補充的是拆任務時的偏好，例如：

- 先資料層與 Migration，再 Services，再 Controller／View
- 前台與後台的 View 任務必須使用 `frontend-template/material-dashboard-pro/`，不要另開一套 CSS 框架
- `[P]` 只標在互不相干、不同檔案的任務

### 可複製修改的提示詞

```text
/speckit-tasks 請依使用者故事分階段，每項任務要有明確檔案路徑，並小到一次能完成。
涉及畫面的任務必須使用 frontend-template/material-dashboard-pro/設計 UI，不要另外引入其他 UI 框架或樣式庫。
```

---

## 步驟 7　`/speckit-analyze`：動手前的一致性檢查

### 目前走到哪個 step

- **步驟**：7
- **指令**：`/speckit-analyze`
- **產出**：交叉比對 `constitution.md`、`spec.md`、`plan.md`、`tasks.md` 的唯讀報告（衝突、遺漏、模糊處，依嚴重程度分級）
- **檔案落點**：**不產生、也不修改任何檔案**

有 CRITICAL 就回到負責的那一步修正（需求 → specify／clarify；設計 → plan；任務 → tasks），不要等到實作再偷改。修正後再跑一次，直到乾淨。

### 這個 step 可以提供哪些網購系統資訊

可以點名要特別核對的地方，例如：spec 是否誤寫技術細節、plan 是否指定 Material Dashboard Pro 且未另引 UI 框架、新功能是否與 `specs/001-shopping-site` 的舊假設衝突。沒特別要強調時，只下指令即可。

### 可複製修改的提示詞

```text
/speckit-analyze 請特別檢查：spec 是否誤入技術細節、plan 與 constitution 是否一致要求使用 frontend-template/material-dashboard-pro/且不得另引其他 UI 框架、每個需求是否都有對應任務。
```

---

## 步驟 8　`/speckit-implement`：依任務實作

### 目前走到哪個 step

- **步驟**：8
- **指令**：`/speckit-implement`
- **產出**：依 `tasks.md` 順序實作程式；每完成一項就在 `tasks.md` 打勾；過程可能執行建置、Migration 等終端機指令（請逐一審查，不要設「永遠允許」）
- **檔案落點**：主要在 `src/ShoppingDemo/`（實際路徑以任務清單為準），並更新同一個功能的 `tasks.md`

建議**分段**下指令，每段結束先 `dotnet build`、再看 `git diff`。規格不明確時應停下來問你，不要自行決定。

### 這個 step 可以提供哪些網購系統資訊

這裡通常不再發明新需求。可以提醒實作約束，例如：

- 先做哪幾個 Phase，做完先停
- View 必須套用 `frontend-template/material-dashboard-pro/`
- 不要另加 UI 框架、不要手動改 Migration、不要碰 `.env` 裡的真實密碼

### 可複製修改的提示詞

可依進度分段貼上：

```text
/speckit-implement 只做 Phase 1 Setup 與 Phase 2 Foundational，完成後執行 dotnet build 並停下來讓我檢查。
畫面相關工作必須使用 frontend-template/material-dashboard-pro/，不得另外引入其他 UI 框架或樣式庫。
```

```text
/speckit-implement 接著做下一個（或下幾個）使用者故事的 Phase，完成後執行 dotnet build，並依 quickstart.md 說明我要手動驗證什麼。
繼續使用 frontend-template/material-dashboard-pro/ 設計 UI，不要改用其他樣式庫。
```

```text
/speckit-implement 完成剩下的 Phase 與 Polish。遇到規格不明確時請停下來問我，不要自行決定。
```

---

## 步驟 9　`/speckit-converge`：確認沒有遺漏

### 目前走到哪個 step

- **步驟**：9
- **指令**：`/speckit-converge`
- **產出**：把程式對照 spec、plan、tasks。結果只有兩種：✅ **Converged**（`tasks.md` 原封不動），或 **Tasks appended**（在 `tasks.md` 的 Convergence 區段追加任務；它不會自己改程式）
- **檔案落點**：若有缺口，更新 `specs/<編號>-<名稱>/tasks.md`；然後回到步驟 8 再實作，再 converge，直到 Converged

最後請你依 `quickstart.md` 實際操作一遍，並讓規格與程式碼一起提交。

### 這個 step 可以提供哪些網購系統資訊

可以請它特別核對：前台／後台是否真的套用指定樣式套件、結帳與購物車規則是否與 spec 一致、介面是否為繁體中文。沒有額外要求時，只下指令即可。

### 可複製修改的提示詞

```text
/speckit-converge 請特別確認：實作是否符合 spec 的驗收條件、畫面是否使用 frontend-template/material-dashboard-pro/且沒有另引其他 UI 框架、tasks.md 與程式是否一致。
```

---

## 最後檢查清單

下指令前：

- [ ] 我在 **Copilot Chat（Agent 模式）** 輸入，而且這次只下**一個** `/speckit-*` 指令
- [ ] 我知道目前是步驟幾（必要時已跑 `python docs/speckit-progress.py`）
- [ ] specify／clarify 的提示詞裡**沒有**框架、資料庫、UI 套件名稱
- [ ] 技術堆疊（ASP.NET Core MVC + MSSQL、Material Dashboard Pro）只寫在 constitution 或 plan（以及後續提醒實作約束的步驟）

每一步完成後：

- [ ] 步驟 1：`.specify/memory/constitution.md` 沒有範本佔位，原則可檢查，並寫明前端套件與後端堆疊
- [ ] 步驟 2：`spec.md` 有可獨立測試的使用者故事與 Given/When/Then，且沒有技術細節
- [ ] 步驟 3：`spec.md` 有 `## Clarifications`，沒有剩下 `[NEEDS CLARIFICATION]`
- [ ] 步驟 4：`plan.md`／`research.md`／`data-model.md`／`quickstart.md` 都在；Constitution Check 有結論；已指定 `frontend-template/material-dashboard-pro/`且不得另引其他 UI 框架
- [ ] 步驟 5（若有做）：檢查表已由你勾選，缺漏已補回規格
- [ ] 步驟 6：`tasks.md` 有分階段、檔案路徑，畫面任務有用到指定樣式套件
- [ ] 步驟 7：analyze 報告沒有未處理的 CRITICAL
- [ ] 步驟 8：`dotnet build` 通過；`tasks.md` 勾選與實際相符；沒有偷加其他 UI 庫或手動改 Migration
- [ ] 步驟 9：結果為 Converged；已依 `quickstart.md` 手動驗收

更細的檢查項與常見問題，見 [speckit-walkthrough.md](speckit-walkthrough.md)。
