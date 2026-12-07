# 「小日子選物」購物網站：SDD 實作步驟（Spec Kit）

> [!IMPORTANT]
> **開始前先完成環境準備**
> 1. 以「系統管理員」身分在 PowerShell 執行 `powershell -ExecutionPolicy Bypass -File docs\lab-env-prepare.ps1`（在 repo 根目錄），安裝 Git、.NET 10 SDK、Node.js LTS、Python 3.13、PowerShell 7、uv、VS Code Insiders 與 GitHub Copilot CLI，並用 uv 安裝 Specify CLI（`specify-cli` 1.4.8）。
> 2. 啟動 Copilot CLI（`copilot`），輸入 `/login` 登入 GitHub 帳號。
> 3. 確認已安裝 **.NET 10 SDK**（`dotnet --version`），且 **SQL Server 服務已啟動**（教室電腦已預裝 SQL Server，不需要 Docker）。
> 4. **重新開啟終端機**，確認 `git --version`、`specify version`（應為 1.4.8）可用；再在 repo 根目錄執行 `specify init --here --force --integration copilot --script ps`（講師會先 Live Demo），把 Spec Kit 的腳本換成 PowerShell 版，**之後不需要 Git Bash**（Git 仍要保留，用來 clone）。init 完先 `git status` 看變更，再執行 `git checkout -- .specify/memory/constitution.md .github/copilot-instructions.md .specify/templates` 還原我們自訂的檔案（實測 constitution 與 copilot-instructions 不會被覆蓋，但 `.specify/templates/` 會被預設範本蓋掉，所以仍要還原）；其餘變更（`.github/skills/`、`.specify/scripts/powershell/`、`init-options.json` 等）保留、不要提交。**沒有做這一步，`/speckit-*` 會去呼叫 bash 腳本，沒有 Git Bash 就會失敗。**詳見 README「如何開始（學員）」第 2 步。
> 5. 準備 Playwright（端對端測試用；腳本跑完後**重新開啟終端機**再執行）：
>    - 安裝 playwright-cli 與它的 skill：`npm install -g @playwright/cli@latest`，再於 repo 根目錄執行 `playwright-cli install --skills=agents`（需要 Node.js 20 以上，腳本已安裝 Node.js LTS）。
>    - .NET 版 Playwright 的瀏覽器：測試專案建好並 `dotnet build` 後，執行 `pwsh bin/Debug/net10.0/playwright.ps1 install`（需要 PowerShell 7，腳本已安裝 `Microsoft.PowerShell`）。
>    - 要看到瀏覽器畫面：PowerShell 用 `$env:HEADED="1"; dotnet test`；bash 才是 `HEADED=1 dotnet test`。

> 每一步先寫要在 VS Code Copilot Chat（Agent 模式）輸入的 `/指令`，下面接著貼入的描述。
> 範圍對齊 `demo-complete`：商品瀏覽、購物車、結帳、訂單、後台商品管理。搜尋、庫存檢查、訂單狀態留給課後練習（庫存檢查見講義第 4 段 4.9 與 `docs/speckit-walkthrough.md` 附錄 A）。
> 開始前：`git switch start`。

## 1. `/speckit-constitution`

````
請以繁體中文（台灣用語）撰寫本專案的開發原則，之後所有程式碼註解、Copilot 對話回覆、規格與計畫文件一律使用繁體中文。
- 安全：所有 POST 表單必須有防偽權杖，模型繫結要使用白名單，不得用 Html.Raw 輸出使用者輸入，錯誤頁面不可洩漏堆疊資訊或連線字串。
- 資料正確：金額一律使用 decimal，幣別為新台幣、顯示到元；購物車數量必須大於 0。
- 簡單優先：這是教學示範，不做登入與權限、金流與物流串接、Email 通知。
- 完成標準：dotnet build 零錯誤零警告，主要流程可以手動走完。

Behavioral guidelines to reduce common LLM coding mistakes. Merge with project-specific instructions as needed.

**Tradeoff:** These guidelines bias toward caution over speed. For trivial tasks, use judgment.

## 1. Think Before Coding

**Don't assume. Don't hide confusion. Surface tradeoffs.**

Before implementing:
- State your assumptions explicitly. If uncertain, ask.
- If multiple interpretations exist, present them - don't pick silently.
- If a simpler approach exists, say so. Push back when warranted.
- If something is unclear, stop. Name what's confusing. Ask.

## 2. Simplicity First

**Minimum code that solves the problem. Nothing speculative.**

- No features beyond what was asked.
- No abstractions for single-use code.
- No "flexibility" or "configurability" that wasn't requested.
- No error handling for impossible scenarios.
- If you write 200 lines and it could be 50, rewrite it.

Ask yourself: "Would a senior engineer say this is overcomplicated?" If yes, simplify.

## 3. Surgical Changes

**Touch only what you must. Clean up only your own mess.**

When editing existing code:
- Don't "improve" adjacent code, comments, or formatting.
- Don't refactor things that aren't broken.
- Match existing style, even if you'd do it differently.
- If you notice unrelated dead code, mention it - don't delete it.

When your changes create orphans:
- Remove imports/variables/functions that YOUR changes made unused.
- Don't remove pre-existing dead code unless asked.

The test: Every changed line should trace directly to the user's request.

## 4. Goal-Driven Execution

**Define success criteria. Loop until verified.**

Transform tasks into verifiable goals:
- "Add validation" → "Write tests for invalid inputs, then make them pass"
- "Fix the bug" → "Write a test that reproduces it, then make it pass"
- "Refactor X" → "Ensure tests pass before and after"

For multi-step tasks, state a brief plan:
```
1. [Step] → verify: [check]
2. [Step] → verify: [check]
3. [Step] → verify: [check]
```

Strong success criteria let you loop independently. Weak criteria ("make it work") require constant clarification.

---

**These guidelines are working if:** fewer unnecessary changes in diffs, fewer rewrites due to overcomplication, and clarifying questions come before implementation rather than after mistakes.



Create principles focused on code quality, testing standards, user experience consistency, and performance requirements

use playwright-cli skill to test frontend with a visible browser (playwright-cli open <url> --headed); run .NET E2E tests with the browser window shown: in PowerShell use $env:HEADED="1"; dotnet test (in bash use HEADED=1 dotnet test)

use MVP，do not overdesign

use zh-tw (all document , chat , program comments)

use SubAgent to execute all test & if error just return important error message
````

## 2. `/speckit-specify`

```
我們要為「小日子選物」做一個繁體中文的線上購物網站。這是一間小店，賣 3C 配件、居家生活、美食伴手禮三類商品，目前用 LINE 接單，常常漏單。

使用者：
- 顧客：不用註冊就能逛商品、加入購物車、結帳。
- 店主：在後台維護商品。

需求：
1. 商品列表：可以依分類篩選，每張商品卡片顯示圖片、名稱、價格（NT$），點進去看詳細說明。
2. 購物車：可以加入商品、修改數量、移除商品，即時顯示小計與總金額。關掉瀏覽器再回來，購物車內容還在。
3. 結帳：填寫收件人姓名、手機、地址，確認後建立訂單，顯示訂單編號，並清空購物車。手機格式不正確或欄位沒填時，要提示錯誤訊息。
4. 訂單：顧客可以看到剛成立的訂單明細，包含商品、數量、單價與總額。
5. 後台：店主可以新增、修改、刪除商品，商品欄位包含名稱、分類、價格、說明、圖片路徑。

驗收重點：顧客從選商品到完成結帳，3 分鐘內可以走完；金額計算正確，不能出現負數或 0 件商品。
```

## 3. `/speckit-clarify`

直接執行，它會一題一題問。建議回答（數字為範例，可自行調整）：

```
購物車內容存在持久 Cookie（保存 7 天，HttpOnly），關掉瀏覽器再回來仍在；訂單編號格式為 yyyyMMdd 加 4 碼流水號；運費固定 NT$80，滿 NT$1,000 免運；不需要發票欄位；每頁顯示 12 件商品；圖片使用範本內建的示範圖。
```

## 4. `/speckit-plan`

```
請依照 constitution 規劃技術實作：
- 技術：ASP.NET Core MVC（.NET 10）+ Entity Framework Core + SQL Server，前端只使用 docs/frontend-template/material-dashboard-pro/ 的版型與元件，不得另外引入其他 UI 框架。
- 架構：Controller 只負責接收請求與回傳畫面，商業規則放在 Services，資料存取透過 EF Core DbContext。
- .NET 10 ASP.NET Core MVC 專案 src/ShoppingDemo，EF Core Code First 加 Migrations，資料庫用 SQL Server（開發環境使用本機已安裝的 SQL Server，教室電腦已預裝，不使用 Docker）。
- 資料表：Category、Product、Order、OrderItem。購物車不存資料庫，存在持久 Cookie（保存 7 天，HttpOnly），不使用 Session。
- Services：ProductService、CartService、OrderService，用 DI 注入 Controller。
- 版面：_Layout 改用 Material Dashboard PRO（~/mdp），前台用卡片列表，後台用表格加表單元件。
- 種子資料：3 個分類、每類 4 件商品。
- 端對端測試：必須撰寫端對端（end-to-end）測試，涵蓋從瀏覽商品、加入購物車到完成結帳的完整顧客流程。
- 端對端測試工具：端對端測試必須使用 Playwright 撰寫與執行。
- 測試覆蓋率：測試覆蓋率必須達到 100%。
- 測試開發模式：必須採用測試驅動開發（TDD），新功能先寫測試、測試失敗後再寫實作，禁止先寫實作再補測試。
- 請產出 research.md、data-model.md、quickstart.md，quickstart 要寫清楚怎麼啟動資料庫、執行 migration、跑起網站。
```

## 5. `/speckit-tasks`

```
請依照 plan 產生任務清單，並依使用者故事分 Phase：基礎建設 → 商品瀏覽 → 購物車 → 結帳與訂單 → 後台商品管理 → 收尾。每個任務要寫明會改哪些檔案，可平行進行的任務標上 [P]。每個 Phase 結束時都要能 dotnet build 成功，並且可以手動驗證。
```

## 6. `/speckit-analyze`

```
請檢查 spec、plan、tasks 三份文件是否一致，列出遺漏的需求、互相矛盾的地方，以及沒有對應任務的驗收條件，並依嚴重程度排序。先不要修改任何檔案。
```

## 7. `/speckit-implement`（Style Improvement with AutoPilot）

先在 Copilot Chat 下方把模式切換到 **AutoPilot**，再用 Style Improvement 的方式，讓 Copilot 依照 `tasks.md` 從第一個任務一路做到最後一個任務，中間不用分批、不用指定任務編號。

```
/speckit-implement 請用 Style Improvement 的方式，依照 tasks.md 從開頭一路做到結束，完成每個任務就打勾。過程中執行 dotnet build 確認可以編譯，並執行 dotnet tool restore 與 dotnet tool run dotnet-ef database update（dotnet-ef 是 local tool，不要用全域的 dotnet ef）。結帳時建立訂單和清空購物車必須在同一個交易內完成。全部完成後更新 quickstart.md，並列出我要打開哪個網址、手動驗證哪些步驟。
```

> 提醒：AutoPilot 會自動執行指令與修改檔案，建議先 `git commit` 目前進度，做完再用 `git diff` 檢查變更。

## 8. 驗收

`dotnet run` 後依序走一遍：逛商品 → 加入購物車 → 改數量 → 結帳 → 看訂單 → 到後台新增商品。

做完後，自己切換 `start`（你的成品）與 `demo-complete`（講師完成版）兩個分支，各自把程式跑起來（`dotnet run`），用瀏覽器目視比較兩邊的畫面與功能即可。

> 註：`demo-complete` 分支的 UI 範本放在根目錄的 `frontend-template/`，`start` 分支則在 `docs/frontend-template/`，兩邊路徑不同屬正常，不需要搬移。
