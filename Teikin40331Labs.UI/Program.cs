using System.Security.Claims;
using Teikin40331Labs.UI.Data;
using Teikin40331Labs.UI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ����������� � LocalDB
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("SqLite")));

// Identity
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
    options.Password.RequireDigit = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;

})
.AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddAuthorization(opt =>
{
    opt.AddPolicy("admin", p =>
    p.RequireClaim(ClaimTypes.Role, "admin"));
});
builder.Services.AddSingleton<IEmailSender, NoOpEmailSender>();
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Настройка HttpClient для игнорирования ошибок SSL в режиме разработки
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddHttpClient<IBookService, ApiBookService>(opt =>
        opt.BaseAddress = new Uri("https://localhost:7002/api/books/"))
        .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = 
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        });
    
    builder.Services.AddHttpClient<IAuthorService, ApiAuthorService>(opt =>
        opt.BaseAddress = new Uri("https://localhost:7002/api/authors/"))
        .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = 
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        });
}
else
{
    builder.Services.AddHttpClient<IBookService, ApiBookService>(opt =>
        opt.BaseAddress = new Uri("https://localhost:7002/api/books/"));
    builder.Services.AddHttpClient<IAuthorService, ApiAuthorService>(opt =>
        opt.BaseAddress = new Uri("https://localhost:7002/api/authors/"));
}


var app = builder.Build();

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

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

await DbInit.SetupIdentityAdmin(app);

app.Run();
