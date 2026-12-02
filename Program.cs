using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Filmdle.Data;
using Filmdle.Models;
using Filmdle.Services;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Rejestracja MVC
builder.Services.AddControllersWithViews();

// Rejestracja bazy SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") 
        ?? "Data Source=filmdle.db"));

// Rejestracja serwisu autoryzacji
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<DailyService>();
builder.Services.AddAntiforgery(o => o.HeaderName = "RequestVerificationToken"); // token z JS (core.js)

// Konfiguracja logowania (Cookie Auth)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
    });

var app = builder.Build();

// Automatyczne utworzenie bazy SQLite i seed danych startowych
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // Nowa baza dostaje losowy numer – po resecie bazy stare wyniki z przeglądarki przestają obowiązywać
    if (dbContext.Database.EnsureCreated())
        dbContext.Database.ExecuteSqlRaw("PRAGMA user_version = " + Random.Shared.Next(1, int.MaxValue));

    var connection = dbContext.Database.GetDbConnection();
    connection.Open();
    using (var command = connection.CreateCommand())
    {
        command.CommandText = "PRAGMA user_version";
        DailyService.DbStamp = Convert.ToString(command.ExecuteScalar()) ?? "0";
    }
    connection.Close();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Bez app.UseDefaultFiles(), aby MVC kontrolowalo glowna strone

app.UseRouting();

app.UseAuthentication(); // Musi byc PRZED UseAuthorization
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();