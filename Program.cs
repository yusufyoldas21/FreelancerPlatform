using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using IsPlatformu.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllers();

// 1. Veritabanı Bağlantısı (Yanlışlıkla silinen kısım)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=IsPlatformu.db";
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

// 2. Kimlik (Identity) Sistemi
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

// Kimlik doğrulama ve yetkilendirme sırası
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();
   app.MapControllers();

app.Run();