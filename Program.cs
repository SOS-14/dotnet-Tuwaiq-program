using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using T.Models;
using T.Hlpers;

var builder = WebApplication.CreateBuilder(args);



// DI for DataBase connections
var connString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<HosbitalContext>(options =>
    options.UseMySql(connString, ServerVersion.AutoDetect(connString)));




builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<HosbitalContext>()
    .AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Auth/Login";
    options.LogoutPath = "/Auth/Logout";
    options.AccessDeniedPath = "/Auth/AccessDenied";
});

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

await AdminSeeder.CreateAdminUser(app);


app.Run();
