using Microsoft.Extensions.FileProviders;
using System.Text.Encodings.Web;
using System.Text.Unicode;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// 讓中文直接輸出為 UTF-8 文字，而不是 &#x...; 編碼（方便閱讀原始碼與除錯）
builder.Services.AddWebEncoders(o => o.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

// UI 範本：把 frontend-template/material-dashboard-pro/assets 對應成 /mdp/...（CSS、JS、字型、圖片）。
// 從專案目錄往上找 frontend-template，開發環境（dotnet run / dotnet watch）直接可用，不必複製檔案進 wwwroot。
// 規則見 .specify/memory/constitution.md 原則 VII；Razor 中以 ~/mdp/css/material-dashboard.min.css 這類路徑引用。
var mdpAssets = FindUp(app.Environment.ContentRootPath,
    Path.Combine("frontend-template", "material-dashboard-pro", "assets"));
if (mdpAssets is not null)
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(mdpAssets),
        RequestPath = "/mdp"
    });
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

static string? FindUp(string startDir, string relativePath)
{
    for (var dir = new DirectoryInfo(startDir); dir is not null; dir = dir.Parent)
    {
        var candidate = Path.Combine(dir.FullName, relativePath);
        if (Directory.Exists(candidate)) return candidate;
    }
    return null;
}
