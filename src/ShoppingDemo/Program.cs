using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using ShoppingDemo.Data;
using ShoppingDemo.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// 讓中文直接輸出為 UTF-8 文字，而不是 &#x...; 編碼（方便閱讀原始碼與除錯）
builder.Services.AddWebEncoders(o => o.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 沒有登入機制：以 Session 記住「這個瀏覽器的購物車」
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<OrderService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

// UI 範本：把範本 assets 對應成 /mdp/...（CSS、JS、字型、圖片）。
// 開發時往上找 frontend-template/；dotnet publish 後改讀發佈目錄的 mdp-assets/（見 csproj）。
// 規則見 .specify/memory/constitution.md 原則 VII；Razor 中以 ~/mdp/css/material-dashboard.min.css 這類路徑引用。
var mdpAssets = ResolveMdpAssets(app.Environment);
if (mdpAssets is not null)
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(mdpAssets),
        RequestPath = "/mdp"
    });
}

// 後台區域：/Admin/Products
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Products}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

static string? ResolveMdpAssets(IWebHostEnvironment env)
{
    foreach (var dir in new[]
    {
        Path.Combine(env.ContentRootPath, "mdp-assets"),
        Path.Combine(AppContext.BaseDirectory, "mdp-assets"),
    })
    {
        if (File.Exists(Path.Combine(dir, "css", "material-dashboard.min.css")))
            return dir;
    }

    return FindUp(env.ContentRootPath,
        Path.Combine("frontend-template", "material-dashboard-pro", "assets"));
}

static string? FindUp(string startDir, string relativePath)
{
    for (var dir = new DirectoryInfo(startDir); dir is not null; dir = dir.Parent)
    {
        var candidate = Path.Combine(dir.FullName, relativePath);
        if (Directory.Exists(candidate)) return candidate;
    }
    return null;
}
