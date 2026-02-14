using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MonAppIdentity.Data;
using MonAppIdentity.Models;

var builder = WebApplication.CreateBuilder(args);

// =======================
// Base de données SQLite
// =======================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// =======================
// ASP.NET Core Identity
// =======================
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
    {
        // Configuration des options Identity
        options.SignIn.RequireConfirmedAccount = false;

        // Mot de passe
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequiredLength = 6;
        options.Password.RequiredUniqueChars = 1;

        // Verrouillage
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        options.Lockout.AllowedForNewUsers = true;

        // Utilisateur
        options.User.RequireUniqueEmail = false;
    })
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// =======================
// Seed initial des produits
// =======================
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!context.Produits.Any())
    {
        context.Produits.AddRange(
            new Produit { Id = Guid.NewGuid(), Nom = "Produit A", Prix = 10, Description = "Description A" },
            new Produit { Id = Guid.NewGuid(), Nom = "Produit B", Prix = 20, Description = "Description B" },
            new Produit { Id = Guid.NewGuid(), Nom = "Produit C", Prix = 30, Description = "Description C" }
        );
        context.SaveChanges();
    }
}

// =======================
// Pipeline HTTP
// =======================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// =======================
// Routes MVC et Razor Pages
// =======================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
