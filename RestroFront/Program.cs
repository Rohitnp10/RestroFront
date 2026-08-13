using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using RestaurantManagementSystem.Web.Middleware;
using RestaurantManagementSystem.Web.Services.Interfaces;
using RestroFront.Extensions;
using RestroFront.Helpers;
using RestroFront.Interfaces;
using RestroFront.Middleware;
using RestroFront.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File(
        "Logs/log-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        shared: true)
    // Separate sink: only logs explicitly tagged "AppLog"
    .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(e =>
            e.Properties.ContainsKey("LogType") &&
            e.Properties["LogType"].ToString() == "\"AppLog\"")
        .WriteTo.File(
            "Logs/manual-.txt",
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 30,
            shared: true))
    .CreateLogger();

var context = new CustomAssemblyLoadContext();
var nativeLibName = OperatingSystem.IsWindows() ? "libwkhtmltox.dll" : "libwkhtmltox.so";
context.LoadUnmanagedLibrary(Path.Combine(AppContext.BaseDirectory, nativeLibName));
builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));

builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";

        options.ExpireTimeSpan = TimeSpan.FromDays(30);

        options.SlidingExpiration = true;

        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.None;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

builder.Services.AddApplicationServices();

builder.Services.AddHttpContextAccessor();

builder.Services.AddSession();

var apiDataProtectionKeysPath =
    builder.Configuration["DataProtection:KeysPath"] ?? @"D:\AppData\RestroFrontApi\Keys";

Directory.CreateDirectory(apiDataProtectionKeysPath);

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(apiDataProtectionKeysPath))
    .SetApplicationName("RestroFrontApi");

if (builder.Environment.IsDevelopment())
{
    Log.Information("DataProtection keys path resolved to: {Path}", Path.GetFullPath(apiDataProtectionKeysPath));
    // ...
}

builder.Services.AddHttpClient<IApiClient, ApiClient>(client =>
{
    client.BaseAddress =
        new Uri(builder.Configuration["ApiSettings:BaseUrl"]!);
    client.Timeout = TimeSpan.FromMinutes(5);
});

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

app.UseStatusCodePagesWithReExecute("/Account/NotFound404");

app.UseRouting();

//Injecting SessionMiddleware
app.UseSession();
app.UseMiddleware<SessionExpiredMiddleware>();
//app.UseMiddleware<JwtSessionMiddleware>();
//app.UseMiddleware<JwtCookieMiddleware>();

app.UseAuthentication();
app.UseMiddleware<JwtCookieReauthMiddleware>();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
