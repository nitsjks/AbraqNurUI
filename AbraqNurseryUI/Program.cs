using AbraqNurseryUI.Options;
using AbraqNurseryUI.Services.Auth;
using AbraqNurseryUI.Services.Site;
using AbraqNurseryUI.Services.Patch;
using AbraqNurseryUI.Services.Line;
using AbraqNurseryUI.Services.Gape;
using AbraqNurseryUI.Services.Variety;

using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure Kestrel limits to prevent HTTP 400 errors due to large headers/cookies
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestHeadersTotalSize = 32768; // 32KB
});

// Configure Data Protection to persist keys (prevents 400 errors on app restarts)
var keysPath = Path.Combine(builder.Environment.ContentRootPath, "keys");
if (!Directory.Exists(keysPath)) Directory.CreateDirectory(keysPath);

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keysPath))
    .SetApplicationName("AbraqOrchidNursery");

// Add Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Configure Options
builder.Services.Configure<ApiOptions>(builder.Configuration.GetSection("Api"));

// Add HttpContextAccessor
builder.Services.AddHttpContextAccessor();

// Add HttpClient
builder.Services.AddHttpClient();

// Register Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ISiteService, SiteService>();
builder.Services.AddScoped<IPatchService, PatchService>();
builder.Services.AddScoped<ILineService, LineService>();
builder.Services.AddScoped<IGapeService, GapeService>();
builder.Services.AddScoped<IVarietyService, VarietyService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // Enable Session

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}"); // Changed default route to Login

app.Run();
