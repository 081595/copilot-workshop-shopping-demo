# Material Dashboard PRO（UI 範本）

本專案**唯一**指定的前端 UI 範本。建立或修改任何畫面（Razor View、版面、表單、表格、圖表）時，MUST 使用這個範本的元件與 CSS class，
MUST NOT 另外引入其他 UI 框架或樣式庫（Tailwind、MUI、其他 Bootstrap 佈景、其他圖示套件等）。
規則的正式條文見 [`.specify/memory/constitution.md`](../../.specify/memory/constitution.md) 原則 VII。

## 來源與版本

| 項目 | 內容 |
|---|---|
| 產品 | Material Dashboard 2 PRO（Creative Tim） |
| 版本 | v3.1.0（`package.json`；壓縮檔為 2024-11 版） |
| 技術 | 靜態 HTML + Bootstrap 5.3.3 + 原生 JS（非 React） |
| 取得方式 | 公司先前購買的授權版本，已用於多個專案 |
| 官方 Demo | <https://demos.creative-tim.com/material-dashboard-pro/> |

> 原壓縮檔的 `index.html` 內含一段會跳轉到官方 Demo 的程式，**刻意不收錄**；本資料夾沒有入口首頁，請從 `pages/` 下的頁面開始看。

## 收錄內容（為了精簡，只留購物網站會用到的部分）

```text
frontend-template/material-dashboard-pro/
├── README.md                 # 本檔
├── package.json              # 範本版本資訊
├── assets/
│   ├── css/                  # material-dashboard(.min).css、nucleo-icons.css、nucleo-svg.css
│   ├── scss/                 # 原始 SCSS（需要改主題色時使用）
│   ├── js/core/              # bootstrap、popper
│   ├── js/material-dashboard(.min).js
│   ├── js/plugins/           # chartjs、choices、countup、datatables、dropzone、quill、nouislider、perfect-scrollbar…（只收參考頁有用到的）
│   ├── fonts/                # nucleo 圖示字型
│   └── img/                  # 參考頁用到的小圖（logo、icon、示範商品圖、登入插圖）
└── pages/                    # 參考頁（只收與購物網站有關的）
    ├── dashboards/           # analytics、sales、discover、automotive、smart-home、blocks-analytics（後台儀表板）
    ├── ecommerce/            # products（列表／詳情／新增／編輯）、orders（列表／詳情）、referral
    ├── authentication/       # signin、signup、reset/basic、error（404、500）
    └── account/invoice.html  # 訂單明細／發票樣式
```

**沒有收錄**：index.html、官方文件、`.map` 原始碼對照檔、gulp 設定、threejs／amcharts／fullcalendar 等本專案不會用到的外掛，以及 applications、team、projects 等與購物無關的頁面，
以及幾張體積很大的背景圖（`bg-smart-home-1.jpg`、`home-decor-1.jpg`、`products/product-11.jpg`；用到它們的參考頁會少一張圖，不影響版型）。
需要其他頁面時，從原始壓縮檔補進來即可，路徑保持一致。

## 參考頁怎麼看

`pages/**.html` 是**靜態參考頁**，用來查「這個畫面要用哪些 class、HTML 結構長怎樣」，直接用瀏覽器開檔案即可預覽（版面會因為相對路徑與外部字型 CDN 略有差異）。
它們**不會**被 ASP.NET 專案發佈或執行。有網路時，部分頁面會從 CDN 載入 Google 字型、Font Awesome Kit 與示範商品圖。

## 在 ASP.NET 專案中引用

`src/ShoppingDemo/Program.cs` 已把 `frontend-template/material-dashboard-pro/assets/` 對應到網址 `/mdp/`（不必把檔案複製進 `wwwroot`，也不會有兩份）。
在 `Views/Shared/_Layout.cshtml` 這樣引用：

```html
<head>
    ...
    <link rel="stylesheet" href="~/mdp/css/nucleo-icons.css" />
    <link rel="stylesheet" href="~/mdp/css/nucleo-svg.css" />
    <link rel="stylesheet" href="~/mdp/css/material-dashboard.min.css" asp-append-version="true" />
    <!-- 不再載入 ~/lib/bootstrap/...：範本已內含 Bootstrap 5.3.3 -->
</head>
<body class="g-sidenav-show bg-gray-100">
    ...
    <script src="~/mdp/js/core/popper.min.js"></script>
    <script src="~/mdp/js/core/bootstrap.min.js"></script>
    <script src="~/mdp/js/material-dashboard.min.js"></script>
    <!-- 需要圖表／表格／上傳時，再加載 ~/mdp/js/plugins/chartjs.min.js、datatables.js、dropzone.min.js… -->
</body>
```

- 自己的補充樣式只放 `wwwroot/css/site.css`，且只能「覆寫」範本的變數或 class，不得引入第二套框架。
- `dotnet publish` 不會自動帶上 `frontend-template/`；要部署時需自行把 `assets/` 一併複製到發佈目錄的 `frontend-template/material-dashboard-pro/assets/`，或改複製到 `wwwroot/mdp/`。
