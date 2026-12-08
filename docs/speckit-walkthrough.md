# Spec Kit 逐步導覽：從一句需求到可執行的購物網站

> 本導覽對應 [GitHub Spec Kit](https://github.com/github/spec-kit)（`specify-cli` **1.4.8**，2026-12-06 依官方 README 與文件驗證）。
> 你會依序執行一組 Copilot 指令；每一步都會在 repo 裡產生看得見的檔案，所以隨時知道自己做到哪裡、完成了多少。

> **分支說明**：`main`／`start` 是**乾淨的起始專案**（只有 Spec Kit 設定、UI 範本與文件，`src/` 是空的 MVC 骨架，沒有 `specs/`）；完成版的**參考實作**在 `demo-complete` 分支（含 `specs/001-shopping-site/` 與完整的 `src/ShoppingDemo/`，已套用 Material Dashboard PRO）。文中「本 repo 的成品」都是指 `demo-complete` 分支（連結已指向該分支，需要有 repo 的存取權）；附錄 A、C 假設 001 已存在，請在 `demo-complete` 分支上做。

## 先讀這段：指令名稱與這個 repo 裡的成品

- **指令寫法**：官方文件以 `/speckit.constitution`、`/speckit.specify`…（有點）說明；**GitHub Copilot 預設使用 skills，實際輸入的是 `/speckit-constitution`、`/speckit-specify`…（連字號）**。本文件一律用連字號。若你用的環境輸入連字號沒反應，改試有點的寫法。
- **在哪裡執行**：這些指令要輸入在 **VS Code 的 Copilot Chat（Agent 模式）**，不是終端機。`specify` 這個命令列工具只負責初始化專案與升級。
- **`specs/001-shopping-site/` 是怎麼來的**：`demo-complete` 分支上的這份是購物網站的「完成品」（`main`／`start` 沒有，由你用 Spec Kit 自己產生）。它依照 Spec Kit 實際安裝的範本與指令定義（`.specify/templates/`、`.github/skills/`）撰寫，並與 `src/ShoppingDemo/` 的程式碼逐項對照。實際在 Copilot 裡執行時，每個人產出的措辭會不同，但**檔案與章節結構一致**，這也是你檢查的重點。
- 這個 repo 已經執行過 `specify init --here --integration copilot`（腳本類型 `sh`），所以 `.specify/` 與 `.github/skills/` 已存在。**Windows 要再執行一次 `specify init --here --force --integration copilot --script ps`**（見下方步驟 0），`/speckit-*` 才會改呼叫 PowerShell 腳本、不需要 Git Bash。
- **沒想法、不知道每一步要提供什麼資訊時**：請打開 [`docs/SDD_SHOPPING_SITE_STEPS.md`](SDD_SHOPPING_SITE_STEPS.md)，直接複製該步驟的描述再改。本導覽著重「產出與檢查」；那份著重「每一步要貼什麼」。

## 進度檢查工具

任何時候想知道做到哪一步，在 repo 根目錄執行（需要 Python 3；只讀取檔案，不修改任何內容）：

```bash
python docs/speckit-progress.py                  # 檢查 specs/ 裡編號最大的功能
python docs/speckit-progress.py 002-stock-check  # 指定功能資料夾
```

輸出範例（`demo-complete` 分支的 001）：每一步顯示 ✅ 完成、🟡 進行中、⬜ 尚未開始，最下面有總進度條。

## 你的進度清單（請自己打勾）

| 完成 | 步驟 | 指令 | 會產生的檔案 |
|---|---|---|---|
| ☐ | 0 | 環境確認 | `.specify/`、`.github/skills/` |
| ☐ | 1 | `/speckit-constitution` | `.specify/memory/constitution.md` |
| ☐ | 2 | `/speckit-specify` | `specs/<編號>-<名稱>/spec.md`、`checklists/requirements.md` |
| ☐ | 3 | `/speckit-clarify` | 更新 `spec.md`（Clarifications） |
| ☐ | 4 | `/speckit-plan` | `plan.md`、`research.md`、`data-model.md`、`quickstart.md`、`contracts/` |
| ☐ | 5 | `/speckit-checklist`（選擇性） | `checklists/<主題>.md` |
| ☐ | 6 | `/speckit-tasks` | `tasks.md` |
| ☐ | 7 | `/speckit-analyze` | （唯讀報告，不產生檔案） |
| ☐ | 8 | `/speckit-implement` | 程式碼；`tasks.md` 逐項打勾 |
| ☐ | 9 | `/speckit-converge` | 回報 `Converged`，或在 `tasks.md` 追加任務 |

流程圖：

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

> 原則：**一次只執行一個指令，檢查結果沒問題再進下一步**。不滿意就在同一個對話裡直接跟 Copilot 說要怎麼改，或手動編輯檔案；檔案就是真相來源。

---

## 步驟 0　環境確認

**做什麼**

```bash
git clone https://github.com/jeff1121/copilot-workshop-shopping-demo.git
cd copilot-workshop-shopping-demo
git switch -c workshop/<你的名字>
python docs/speckit-progress.py
```

- 需要：Python 3.11+、[uv](https://docs.astral.sh/uv/)、VS Code + GitHub Copilot。環境準備腳本（`docs\lab-env-prepare.ps1`）已安裝 uv 與 Specify CLI；重開終端機後確認：

```bash
specify version                                   # 應顯示 CLI Version 1.4.8
```

  沒有 `specify` 時手動安裝：`uv tool install specify-cli==1.4.8`。
- **Windows 使用者（課堂上自己做）**：在 repo 根目錄執行下面的指令，把 Spec Kit 腳本從 bash 版換成 PowerShell 版（之後不需要 Git Bash）。先 `git status` 確認乾淨，init 完再 `git status`，並還原我們自訂的檔案；其餘變更保留、不要提交：

```bash
specify init --here --force --integration copilot --script ps
git checkout -- .specify/memory/constitution.md .github/copilot-instructions.md .specify/templates
```

  實測（Windows、1.4.8）：constitution 與 `copilot-instructions.md` 不會被覆蓋；`.specify/templates/` 會被預設範本覆蓋（失去原則 VII 的 UI 範本提示），所以要還原；`.github/skills/`、`.specify/init-options.json`、新增的 `.specify/scripts/powershell/` 是換成 ps 版的結果，要保留。完整說明見 [README](../README.md) 的「如何開始（學員）」第 2 步。
- **想從空資料夾自己建立一個 Spec Kit 專案**（示範用）：`specify init my-project --integration copilot`（舊版文件的 `--ai copilot` 已改為 `--integration copilot`；Windows 加 `--script ps`）。

**檢查後再往下**

- [ ] `python docs/speckit-progress.py` 的步驟 0 顯示 ✅
- [ ] 在 Copilot Chat 輸入 `/speckit` 會看到 `speckit-constitution`、`speckit-specify`… 等指令（沒看到：確認 VS Code Insiders 已更新並登入 GitHub Copilot，且已啟用 Agent Skills 相關設定，並重新載入視窗）

---

## 步驟 1　`/speckit-constitution`：訂下專案原則

**輸入**（Copilot Chat，Agent 模式）

```text
/speckit-constitution 為這個 ASP.NET Core MVC 購物網站示範專案建立原則，全部使用繁體中文（台灣用語）。
請整合 #file:.github/copilot-instructions.md 目前的慣例，涵蓋：
1) 規格先於程式，不明確就先釐清；
2) 分層清楚：Controller 精簡、跨實體的商業規則放 Services、View 不查資料庫；
3) 安全預設：POST 一律防偽權杖與 [Bind] 白名單、購物車操作限定在自己的購物車、密碼不進版本控制；
4) 資料正確：只用 EF Core Migration、金額用 decimal（新台幣，顯示到元）、訂單保存商品名稱與單價快照、結帳在同一個交易；
5) 簡單優先：無登入、不加額外前端框架、NuGet 套件版本固定；
6) 介面與文件使用繁體中文；
7) UI 範本：前端 UI 必須使用 docs/frontend-template/material-dashboard-pro/ 的 Material Dashboard PRO（重用其元件與 CSS class，經 /mdp/ 路徑引用）；MUST NOT 新增任何其他 UI 框架或樣式庫（Tailwind、MUI、其他 Bootstrap 佈景等）。
技術限制：.NET 10、EF Core 10.0.15、SQL Server。完成標準：dotnet build 零錯誤、零警告。
```

**Copilot 會產生**：`.specify/memory/constitution.md`——把範本的 `[PRINCIPLE_1_NAME]` 等佔位換成具體原則，加上「技術限制」「開發流程」「Governance」與版本號。

**`demo-complete` 分支的成品**：[`.specify/memory/constitution.md`](../.specify/memory/constitution.md)（7 條原則，Version 1.2.2；原則 VII 是 UI 範本規則，見下方「UI 範本在流程中的角色」與附錄 C）

**檢查後再往下**

- [ ] 檔案裡**沒有**殘留 `[PRINCIPLE_` 或 `[PROJECT_NAME]` 之類的方括號佔位
- [ ] 每條原則都用 MUST／MUST NOT 寫成可檢查的句子，而不是「要寫好程式」這種空話
- [ ] 原則沒有互相衝突；與 `.github/copilot-instructions.md` 一致

---

## 步驟 2　`/speckit-specify`：寫下「做什麼、為什麼」

**輸入**（只談需求與使用者價值，**不要提技術**）

```text
/speckit-specify 小店老闆目前用 LINE 接單，訂單常漏、金額要手算。我們要做一個免註冊的中文購物網站：
顧客可以瀏覽商品並查看價格與介紹；可以把商品放進購物車，修改數量或移除；結帳只需留下收件人姓名、電話、地址，結帳成功後成立訂單。
店主可以看到所有訂單與每張訂單買了什麼，也可以自己新增、修改、刪除商品。
最陽春即可：會員、金流、物流都不在這次範圍。介面全部使用繁體中文，金額為新台幣、顯示到元。
```

**Copilot 會產生**

- `specs/001-shopping-site/spec.md`：使用者故事（含優先順序 P1/P2）、每個故事的 Acceptance Scenarios（Given/When/Then）、Edge Cases、Functional Requirements（FR-001…）、Key Entities、Success Criteria、Assumptions
- `specs/001-shopping-site/checklists/requirements.md`：規格品質檢查表
- 規格中最多 3 個 `[NEEDS CLARIFICATION]` 標記（關鍵但需要你決定的事）

> 預設**不會**自動建立 Git 分支。想要分支請自己做：`git switch -c 001-shopping-site`。資料夾名稱由 Copilot 依內容命名，你的可能和這裡不同。

**`demo-complete` 分支的成品**：[`specs/001-shopping-site/spec.md`](https://github.com/jeff1121/copilot-workshop-shopping-demo/blob/demo-complete/specs/001-shopping-site/spec.md)、[`checklists/requirements.md`](https://github.com/jeff1121/copilot-workshop-shopping-demo/blob/demo-complete/specs/001-shopping-site/checklists/requirements.md)

**檢查後再往下**

- [ ] 每個使用者故事都能「獨立測試」，而且有優先順序
- [ ] 規格裡**沒有**程式語言、框架、資料表名稱（那是 plan 的事）
- [ ] 需求都能驗證（有數字、有範圍），例如「數量上限 99」而不是「數量要合理」
- [ ] 「不在範圍內」寫清楚了（Assumptions）：會員、金流、物流…
- [ ] `python docs/speckit-progress.py` 的步驟 2 ✅

---

## 步驟 3　`/speckit-clarify`：把模糊處問清楚

**輸入**

```text
/speckit-clarify 請特別釐清：沒有登入時誰能看訂單、「下架」要刪除還是隱藏、庫存與訂單狀態這版要不要做、重複加入購物車與數量上限。
```

**Copilot 會做**：一次問你最多 5 個問題（通常附建議選項），你回答後它把答案寫回 `spec.md` 的 `## Clarifications` 區段，並同步修正對應的需求。

**`demo-complete` 分支的成品**：`spec.md` 的 Clarifications（5 題）：訂單全部顯示（示範版）、下架先做刪除並保留訂單快照、庫存只顯示不扣減、訂單不做狀態、重複加入累加且上限 99。

**檢查後再往下**

- [ ] `spec.md` 出現 `## Clarifications`，每題都有明確答案
- [ ] 規格中**沒有**剩下 `[NEEDS CLARIFICATION]`
- [ ] 你的回答也有反映在需求（FR）或 Assumptions 裡，而不是只留在問答
- [ ] （可再執行一次 `/speckit-clarify` 問別的面向，直到你覺得夠清楚）

---

## 步驟 4　`/speckit-plan`：決定「怎麼做」

**輸入**（這一步才談技術）

```text
/speckit-plan 使用 ASP.NET Core MVC（.NET 10）與 EF Core 10.0.15 + SQL Server（本機 SQL Server 2019 以上，教室電腦已預裝；Docker Compose 只作為自己電腦的備案）。
購物車存在資料庫，用 Session 只記住購物車編號；店主後台使用 MVC Area（/Admin/Products）；
購物車與結帳規則放在 Services（CartService、OrderService）；前端使用 docs/frontend-template/material-dashboard-pro/（Material Dashboard PRO，依 constitution 原則 VII）；不做登入、不建立測試專案。請遵守 constitution。
```

**Copilot 會產生**（都在 `specs/001-shopping-site/`）

| 檔案 | 內容 |
|---|---|
| `plan.md` | 摘要、Technical Context、**Constitution Check**（逐條對照原則）、專案結構、Complexity Tracking |
| `research.md` | 每個技術決策：Decision / Rationale / Alternatives considered |
| `data-model.md` | 實體、欄位、關聯、驗證規則、狀態轉換（含 mermaid ER 圖） |
| `contracts/` | 對外介面契約（本專案是 HTTP 路由與表單：`contracts/routes.md`） |
| `quickstart.md` | 可執行的驗證步驟 |

**`demo-complete` 分支的成品**：[`plan.md`](https://github.com/jeff1121/copilot-workshop-shopping-demo/blob/demo-complete/specs/001-shopping-site/plan.md)、[`research.md`](https://github.com/jeff1121/copilot-workshop-shopping-demo/blob/demo-complete/specs/001-shopping-site/research.md)、[`data-model.md`](https://github.com/jeff1121/copilot-workshop-shopping-demo/blob/demo-complete/specs/001-shopping-site/data-model.md)、[`contracts/routes.md`](https://github.com/jeff1121/copilot-workshop-shopping-demo/blob/demo-complete/specs/001-shopping-site/contracts/routes.md)、[`quickstart.md`](https://github.com/jeff1121/copilot-workshop-shopping-demo/blob/demo-complete/specs/001-shopping-site/quickstart.md)

**檢查後再往下**

- [ ] `plan.md` 的 Technical Context 沒有 `NEEDS CLARIFICATION`
- [ ] **Constitution Check 每一條都有結論**（通過，或在 Complexity Tracking 說明為何違反）
- [ ] `data-model.md` 的實體與 `spec.md` 的 Key Entities 對得上；刪除行為、快照欄位都寫了
- [ ] `research.md` 的每個決策都有「為什麼」與「考慮過的替代方案」
- [ ] `quickstart.md` 的每個情境都能對回 `spec.md` 的 Acceptance Scenarios

---

## 步驟 5　`/speckit-checklist`（選擇性）：幫「需求」做單元測試

```text
/speckit-checklist 聚焦在購物車與結帳的需求品質：有沒有遺漏邊界情境、驗證規則是否明確、錯誤訊息是否定義。
```

**產生**：`specs/<功能>/checklists/<主題>.md`，每一項都是在問「需求寫清楚了嗎」（不是在測程式）。
**檢查**：逐項由**你**判斷並打勾；有缺漏就回到 `/speckit-clarify` 或 `/speckit-specify` 補。（`/speckit-implement` 開始前會檢查這些勾選狀態。）

- [ ] 沒有未處理的缺漏項目（或已決定接受風險）

---

## 步驟 6　`/speckit-tasks`：拆成可執行的任務

**輸入**

```text
/speckit-tasks
```

**Copilot 會產生**：`specs/001-shopping-site/tasks.md`，依階段分組：

1. **Phase 1 Setup**、**Phase 2 Foundational**（阻擋所有故事的前置工作）
2. **每個使用者故事一個 Phase**（依 P1、P2 順序；每階段結尾有 Checkpoint）
3. **Polish**

任務格式：`- [ ] T017 [P] [US2] 說明與檔案路徑`——`[P]` 表示可平行（不同檔案、無相依），`[US2]` 表示屬於哪個故事。

**`demo-complete` 分支的成品**：[`tasks.md`](https://github.com/jeff1121/copilot-workshop-shopping-demo/blob/demo-complete/specs/001-shopping-site/tasks.md)（39 項任務、8 個 Phase；除了「在真實 SQL Server 上跑 quickstart」之外都已打勾）

**檢查後再往下**

- [ ] 每個使用者故事都有自己的 Phase，而且能獨立驗證（Checkpoint）
- [ ] 每項任務都有明確的檔案路徑，小到一次能完成
- [ ] `[P]` 只標在真的互不相干的任務（同一個檔案的任務不可標 `[P]`）
- [ ] 任務順序符合相依：先資料層與前置工作，再各故事
- [ ] `python docs/speckit-progress.py` 的步驟 6 ✅（會顯示任務總數）

---

## 步驟 7　`/speckit-analyze`：動手前的一致性檢查

**輸入**

```text
/speckit-analyze
```

**Copilot 會做**：**唯讀**地交叉比對 `constitution.md`、`spec.md`、`plan.md`、`tasks.md`，列出衝突、遺漏與模糊之處（例如「某個需求沒有對應任務」「計畫違反 constitution」），依嚴重程度分級；**不會修改任何檔案**。

**檢查後再往下**

- [ ] 報告中沒有 CRITICAL 項目（constitution 衝突、需求沒有任務…）
- [ ] 有問題就回到**負責的那一步**修正（需求問題 → specify／clarify；設計問題 → plan；任務問題 → tasks），**不要**直接在實作時偷改
- [ ] 修正後重跑 `/speckit-analyze`，直到乾淨

---

## 步驟 8　`/speckit-implement`：依任務實作

**輸入**（Style Improvement with AutoPilot：先在 Copilot Chat 把模式切換到 **AutoPilot**，再照 `tasks.md` 從頭做到尾）

> 提醒：AutoPilot 會自動執行指令與修改檔案，執行前請先 `git commit` 目前進度，做完再用 `git diff` 檢查變更。

```text
/speckit-implement 請用 Style Improvement 的方式，依照 tasks.md 從開頭一路做到結束，完成每個任務就打勾。過程中執行 dotnet build 確認可以編譯，並執行 dotnet tool restore 與 dotnet tool run dotnet-ef database update（dotnet-ef 是 local tool，不要用全域的 dotnet ef）。結帳時建立訂單和清空購物車必須在同一個交易內完成。全部完成後依 quickstart.md 說明我要手動驗證什麼。遇到規格不明確時請停下來問我，不要自行決定。
```

**Copilot 會做**：依 `tasks.md` 順序與 `[P]` 標記執行，每完成一項就在 `tasks.md` 打勾；過程中會執行終端機指令（建置、Migration），**請逐一審查**（見講義第 2 段的安全習慣）。

**`demo-complete` 分支的成品**：`src/ShoppingDemo/`（任務與檔案對應見 `tasks.md`）

**檢查後再往下（每一段都做）**

- [ ] `dotnet build` 零錯誤、零警告
- [ ] `git diff --stat` 看起來和任務裡的檔案路徑一致，沒有奇怪的額外檔案
- [ ] 沒有手動改 `Migrations/`、沒有偷加 NuGet 套件、沒有碰 `.env`
- [ ] `tasks.md` 的勾選與實際完成相符；`python docs/speckit-progress.py` 的實作進度在增加

---

## 步驟 9　`/speckit-converge`：確認沒有遺漏

**輸入**

```text
/speckit-converge
```

**Copilot 會做**：把程式碼對照 spec、plan、tasks，列出分級的發現。結果只有兩種：

- ✅ **Converged**：沒有缺口，`tasks.md` 原封不動 → 可以進入審查／提交
- **Tasks appended**：發現缺口，它在 `tasks.md` 的 *Convergence* 區段**追加**新任務（它不會自己改程式）→ 再跑一次 `/speckit-implement`，然後再 `/speckit-converge`，直到 Converged

**最後的人工驗收**

- [ ] 依 `quickstart.md` 實際操作一遍（對應 spec 的 Acceptance Scenarios）
- [ ] `git status` 乾淨後 commit：規格文件與程式碼**一起**提交
- [ ] `python docs/speckit-progress.py` 顯示全部完成

---

## UI 範本在流程中的角色（Material Dashboard PRO）

這個 repo 內建一套前端 UI 範本：[`docs/frontend-template/material-dashboard-pro/`](frontend-template/material-dashboard-pro/README.md)（Material Dashboard PRO v3.1.0，Bootstrap 5.3.3 靜態範本，含 CSS／JS／圖示字型與購物網站會用到的參考頁）。
它的用途是讓「畫面長相」也變成規格的一部分，而不是每次請 AI 自由發揮：

```text
constitution（原則 VII）寫明：UI 必須用這套範本、不得另引其他框架
   → plan.md（UI Template 欄位 + Constitution Check）再確認一次
   → tasks.md 的畫面任務標明要重用哪一張參考頁
   → /speckit-implement：coding agent 讀到規格，自動套用範本的版面、元件與 CSS class
   → /speckit-analyze、/speckit-converge：檢查有沒有偷加 Tailwind、MUI 等其他 UI 庫
```

| 角色 | 在哪裡 |
|---|---|
| 規則（MUST／MUST NOT） | `.specify/memory/constitution.md` 原則 VII；精簡版在 `.github/copilot-instructions.md` |
| 規格落地 | `demo-complete` 分支 `specs/001-shopping-site/plan.md` 的 UI Template 與 Constitution Check；`plan-template.md`、`tasks-template.md` 內有提示，新功能的 plan／tasks 會自動帶出 |
| 檔案 | `docs/frontend-template/material-dashboard-pro/assets/`（css、js、fonts、img、scss）與 `pages/`（儀表板、商品、訂單、登入的參考頁） |
| 讓網站讀得到 | `src/ShoppingDemo/Program.cs` 把 `assets/` 對應到 `/mdp/`；`_Layout.cshtml` 以 `~/mdp/css/material-dashboard.min.css`、`~/mdp/js/core/bootstrap.min.js` 引用 |

**學員示範（約 3 分鐘，附錄 C 有完整提示詞）**

1. 打開 `constitution.md` 的原則 VII，唸出 MUST／MUST NOT；再開 `docs/frontend-template/material-dashboard-pro/pages/ecommerce/products/products-list.html` 用瀏覽器預覽，看「它長這樣」。
2. 在 Copilot Chat 輸入附錄 C 的提示詞，**不要**在提示詞裡教它怎麼引用範本，只說「依 constitution 改畫面」。
3. 看 Copilot 自己讀 constitution → 改 `_Layout.cshtml` 引用 `/mdp/...` → 商品列表改用範本的 card／table class；`git diff` 確認沒有新增其他框架。
4. 執行 `dotnet run`，瀏覽器看畫面改變；再問它「請加上 Tailwind」，觀察它因原則 VII 而拒絕或要求先修訂 constitution。

> 現況：`main`／`start` 的 `_Layout.cshtml` 只引用 `~/mdp/...` 的 CSS／JS，還沒有 sidenav、navbar 等版面，也沒有任何畫面；範本在你自己產生的功能裡套用。`demo-complete` 分支則已把前後台全部換成範本，可對照。

---

## 附錄 A　工作坊練習：功能 002「結帳檢查並扣減庫存」

> 目標：自己從頭走完一次上面的步驟，對象是**已經存在的購物網站**（新功能，不是重做 001）。
> **本附錄需要 001 已存在：請先 `git switch demo-complete`（`main`／`start` 沒有 001 的程式與規格）。**
> 建議先 `git switch -c workshop/002-stock-check`。資料夾名稱由 Copilot 自動產生（例如 `specs/002-stock-check/`），以你的實際名稱為準。
> 重點：**002 會改變 001 的行為**（001 規定庫存只顯示，庫存 0 仍可購買）——新規格必須明確寫出「取代哪一條舊規則」，這正是 `/speckit-analyze` 要幫你抓的東西。

| 步驟 | 輸入（完整可複製） |
|---|---|
| 2 specify | `/speckit-specify 結帳時要檢查並扣減庫存：購物車內任何商品的數量超過庫存時，不可成立訂單，並明確告訴顧客是哪個商品、目前剩餘多少件；成立訂單時要扣減庫存；兩位顧客同時購買最後一件時只能有一位成功，庫存不可以變成負數。商品庫存為 0 時，商品列表與詳情要顯示「已售完」且不能加入購物車。這個功能會取代 specs/001-shopping-site 中「庫存只顯示、不檢查也不扣減」的假設，請在規格中明確寫出被取代的規則。` |
| 3 clarify | `/speckit-clarify 請釐清：加入購物車時是否也要檢查庫存、庫存不足的訊息格式、兩人同時購買失敗的那一位會看到什麼、後台把庫存改小時購物車裡已有的數量怎麼辦。` |
| 4 plan | `/speckit-plan 沿用 001 的技術堆疊與 constitution。在 OrderService 內於同一個交易中檢查並扣減庫存。請在 research.md 比較兩種避免超賣的做法：Product 加 RowVersion 的樂觀並行，以及條件式更新（UPDATE … WHERE Stock >= 數量），說明你的選擇與理由。不新增 NuGet 套件；若需要資料表變更，使用 EF Migration。` |
| 6 tasks | `/speckit-tasks` |
| 7 analyze | `/speckit-analyze` |
| 8 implement | `/speckit-implement 先完成資料層與 OrderService 的任務（含 Migration），完成後 dotnet build 並停下來讓我檢查。` → 檢查後 → `/speckit-implement 完成其餘任務。` |
| 9 converge | `/speckit-converge` |

**建議回答（步驟 3 的 clarify）**：加入購物車與結帳都要檢查；訊息格式「〈商品名稱〉庫存不足，目前剩餘 N 件」；併發失敗的人看到同樣的庫存不足訊息並被帶回購物車；後台把庫存改小時，購物車內的數量不自動調整，結帳時才檢查。

**最後驗證**：到後台把某商品庫存改成 1 → 前台加入 2 件並結帳 → 應被擋下並顯示「庫存不足，目前剩餘 1 件」；庫存改成 5 → 加入 2 件結帳成功 → 後台看到庫存變成 3；庫存 0 的商品顯示「已售完」且不能加入。

**加分題**：再走一遍流程，做功能 003「訂單狀態流程」（待處理 → 已出貨 → 已完成，待處理可取消）。

---

## 附錄 C　示範：讓 coding agent 依 constitution 自動套用 UI 範本

> 目標：體驗「規格寫了 UI 規則 → coding agent 自動照做」。
> **在 `main`／`start` 分支做時，畫面是你自己用 Spec Kit 新產生的，步驟 1 的 `specs/001-shopping-site/plan.md` 請改成你自己的 `plan.md`；`demo-complete` 已完成遷移，只能對照。**建議先 `git switch -c workshop/mdp-ui`。時間約 10 分鐘（講師示範 3 分鐘，其餘當課後練習）。
> 前置：repo 內已有 `docs/frontend-template/material-dashboard-pro/`，且 `Program.cs` 已提供 `/mdp/` 路徑；constitution 原則 VII 已訂好。

| 步驟 | 輸入（完整可複製） |
|---|---|
| 1 確認規則 | `請閱讀 #file:.specify/memory/constitution.md 原則 VII 與 #file:specs/001-shopping-site/plan.md 的 UI Template，用三句話說明前端 UI 在這個專案要遵守什麼規則。` |
| 2 specify | `/speckit-specify 把前台與後台所有畫面的外觀統一成同一套設計：版面、導覽列、商品卡片、商品與訂單表格、表單、按鈕與提示訊息都要有一致的視覺風格；功能與資料不變。` |
| 3 plan | `/speckit-plan 請遵守 constitution 的 UI 範本規則；列出每個畫面要重用範本的哪一張參考頁；沒有例外的話 plan.md 的 Complexity Tracking 寫「無」。` |
| 4 tasks | `/speckit-tasks`（畫面任務要註明參考頁；最後一項要移除 `wwwroot/lib/bootstrap` 與 `_Layout` 對它的引用） |
| 5 analyze | `/speckit-analyze 請特別檢查 plan 與 tasks 是否都遵守 constitution 原則 VII，且沒有引入其他 UI 框架。` |
| 6 implement | `/speckit-implement 先完成 _Layout.cshtml 與商品列表頁，dotnet build 通過後停下來讓我檢查。` → `dotnet run` 看畫面 → `/speckit-implement 完成其餘任務。` |

**檢查**：`git diff` 中 `_Layout.cshtml` 引用的是 `~/mdp/...`；`.csproj` 與 `wwwroot` 沒有新增 Tailwind、MUI 等；`dotnet build` 零錯誤零警告；`plan.md` 的 Complexity Tracking 為「無」（或只列有理由的例外）。

**反向測試**：輸入「請在商品頁加上 Tailwind CSS 的卡片樣式」，Copilot 應該指出違反原則 VII，並建議改用範本的 class，或先用 `/speckit-constitution` 修訂原則。

---

## 附錄 B　常見問題

| 狀況 | 處理 |
|---|---|
| 輸入 `/speckit-…` 沒有反應 | 確認在 Copilot Chat 輸入（不是終端機）、VS Code 與擴充套件是最新版、已載入 `.github/skills/`；重新載入視窗。也可試有點的寫法 `/speckit.specify` |
| Copilot 一次做太多（把 plan、tasks 都做完） | 每次只下一個指令；用 `Ctrl+Z`／`git restore` 還原多做的檔案 |
| `spec.md` 裡寫了很多技術細節 | 要求「移除實作細節，只留使用者價值與可驗證的需求」，技術放進 `/speckit-plan` |
| `/speckit-plan` 說找不到 spec | 先確認 `.specify/feature.json` 指向正確的功能資料夾，或先 `git switch` 到對應功能分支再試 |
| Windows 執行腳本失敗（找不到 bash／sh） | 還沒換成 PowerShell 版：執行 `specify init --here --force --integration copilot --script ps`，再 `git checkout -- .specify/memory/constitution.md .github/copilot-instructions.md .specify/templates`（見步驟 0） |
| `/speckit-implement` 要跑的指令不對 | 拒絕該指令並說明正確做法；不要設定「永遠允許」 |
| `/speckit-analyze` 報了一堆問題 | 先處理 CRITICAL；回到負責的步驟修正，再重跑 |
| 規格與程式不一致 | 以規格為準：先改規格，再用 `/speckit-implement` 或 `/speckit-converge` 補齊 |
