using CODmarketplace.Data;
using CODmarketplace.Services;
using CODmarketplace.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System;

var builder = WebApplication.CreateBuilder(args);

// 1) Add MVC (controllers + views) with runtime compilation for easier edits
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

// 2) Register DbContext using SQL Server LocalDB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// 3) Register custom services via interfaces for clean layering
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IMarketService, MarketService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

// 4) Add cookie authentication (simple, no Identity)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
        options.Cookie.Name = "CODMarket.Auth";
        options.SlidingExpiration = true;
    });

var app = builder.Build();

// 5) Use developer friendly error page in Development
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// 6) Standard middleware pipeline
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 7) Enable auth (must come before MapControllerRoute)
app.UseAuthentication();
app.UseAuthorization();

// 8) Default route → Items/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Items}/{action=Index}/{id?}");

app.Run();
