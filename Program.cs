using System.Reflection;
using AspNetCoreHero.ToastNotification;
using AspNetCoreHero.ToastNotification.Extensions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using SinavPro.Hubs;
using SinavPro.Localisation;
using SinavPro.Models;
using SinavPro.Repositories;
using SinavPro.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------- MVC ----------
builder.Services.AddControllersWithViews(options =>
{
    // Nullable olmayan string alanlar (Description vb.) otomatik [Required] sayılmasın
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

// ---------- Repository'ler ----------
builder.Services.AddScoped(typeof(GenericRepository<>));
builder.Services.AddScoped<CategoryRepository>();
builder.Services.AddScoped<ExamRepository>();
builder.Services.AddScoped<QuestionRepository>();
builder.Services.AddScoped<ExamAttemptRepository>();
builder.Services.AddScoped<UserAnswerRepository>();

// ---------- Servisler ----------
builder.Services.AddScoped<PhotoService>();
builder.Services.AddScoped<AdminNotifier>();

// ---------- Veritabanı (EF Core / SQL Server) ----------
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("sqlCon"));
});

// ---------- AutoMapper ----------
builder.Services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());

// ---------- Toast Notification ----------
builder.Services.AddNotyf(config =>
{
    config.DurationInSeconds = 10;
    config.IsDismissable = true;
    config.Position = NotyfPosition.BottomRight;
});

// ---------- ASP.NET Core Identity ----------
builder.Services.AddIdentity<AppUser, AppRole>(options =>
{
    options.User.RequireUniqueEmail = true;

    options.Password.RequireUppercase = true;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(3);
    options.Lockout.MaxFailedAccessAttempts = 3;
})
.AddDefaultTokenProviders()
.AddErrorDescriber<ErrorDescription>()
.AddClaimsPrincipalFactory<AppClaimsPrincipalFactory>()   // FullName + PhotoUrl claim'leri
.AddEntityFrameworkStores<AppDbContext>();

// Rol değişince güvenlik damgası yenilenir; açık oturumlar en geç 5 dakikada bir yeniden doğrulanır (varsayılan 30 dk)
builder.Services.Configure<SecurityStampValidatorOptions>(opt => opt.ValidationInterval = TimeSpan.FromMinutes(5));

builder.Services.ConfigureApplicationCookie(opt =>
{
    var cookieBuilder = new CookieBuilder
    {
        Name = "SinavProCookie",
        HttpOnly = true
    };
    opt.LoginPath = new PathString("/Home/Login");
    opt.LogoutPath = new PathString("/Home/Logout");
    opt.AccessDeniedPath = new PathString("/Home/AccessDenied");
    opt.Cookie = cookieBuilder;
    opt.ExpireTimeSpan = TimeSpan.FromDays(15);
    opt.SlidingExpiration = true;
});

// ---------- Dosya yükleme (wwwroot erişimi) ----------
builder.Services.AddSingleton<IFileProvider>(new PhysicalFileProvider(Directory.GetCurrentDirectory()));

// ---------- SignalR ----------
builder.Services.AddSignalR();

var app = builder.Build();

// ---------- Migration + Seed (idempotent) ----------
// Add-Migration / Update-Database komutları da Program.cs'i çalıştırır; bu yüzden
// design-time'da seed ATLANIR (aksi halde henüz olmayan veritabanı yüzünden komut hata verir).
if (!EF.IsDesignTime)
{
    using var scope = app.Services.CreateScope();
    try
    {
        await SeedData.InitializeAsync(scope.ServiceProvider, app.Logger);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex,
            "Veritabanı hazırlanırken hata oluştu. appsettings.json > ConnectionStrings:sqlCon bağlantı cümlesini ve " +
            "Add-Migration Ilk / Update-Database adımlarını kontrol edin.");
    }
}

// ---------- HTTP pipeline ----------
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

app.UseNotyf();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHub<GeneralHub>("/general-hub");

app.Run();
