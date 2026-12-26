
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StokSiparisYonetim.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Veritabaný baðlantýsý
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// Kullanýcý ve rol yönetimi
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;

    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;

    // Hesap güvenliði
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// Giriþ ve yetkilendirme ayarlarý
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Hesap/Giris";
    options.AccessDeniedPath = "/Hata/ErisimYasak";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

// Giriþ yapmamýþ kullanýcýlar varsayýlan olarak engellenir.
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

// OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Roller ilk çalýþtýrmada oluþturulur.
using (var scope = app.Services.CreateScope())
{
    var rolYonetimi = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    string[] roller = { "Admin", "Personel" };

    foreach (var rol in roller)
    {
        if (!await rolYonetimi.RoleExistsAsync(rol))
        {
            await rolYonetimi.CreateAsync(new IdentityRole(rol));
        }
    }
}

// OpenAPI yalnýzca geliþtirme ortamýnda yayýnlanýr.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Merkezi hata yönetimi
app.UseExceptionHandler("/Hata/Genel");

// 404 ve diðer HTTP durum kodlarý için özel sayfa
app.UseStatusCodePagesWithReExecute(
    "/Hata/Durum",
    "?kod={0}"
);

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.MapControllers();

app.Run();
