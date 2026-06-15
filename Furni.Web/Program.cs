using Furni.Web.Data;
using Furni.Web.Models;
using Furni.Web.Repositories.Implements;
using Furni.Web.Repositories.Interfaces;
using Furni.Web.Services.Implements;
using Furni.Web.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity
builder.Services.AddIdentity<AppUser, Role>()
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddControllersWithViews();

// Repositories
builder.Services.AddScoped<IGenericRepository<Product>, GenericRepository<Product>>();
builder.Services.AddScoped<IGenericRepository<Basket>, GenericRepository<Basket>>();
builder.Services.AddScoped<IGenericRepository<BasketItem>, GenericRepository<BasketItem>>();
//builder.Services.AddScoped<IGenericRepository<Order>, GenericRepository<Order>>();
//builder.Services.AddScoped<IGenericRepository<OrderItem>, GenericRepository<OrderItem>>();

// Services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IAccoutService, AccoutService>();
builder.Services.AddScoped<IBasketService, BasketService>();
builder.Services.AddScoped<IBlogService, BlogService>();
//builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IEmailService, EmailService>();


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

app.UseAuthorization();

app.MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
          );

app.MapControllerRoute(
   name: "default",
pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

    // Rolları yarat
    if (!await roleManager.RoleExistsAsync("Admin"))
        await roleManager.CreateAsync(new Role { Name = "Admin", Description = "Administrator" });

    if (!await roleManager.RoleExistsAsync("User"))
        await roleManager.CreateAsync(new Role { Name = "User", Description = "Regular User" });

    // Admin istifadəçi yarat
    var adminEmail = "admin@furni.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        var admin = new AppUser
        {
            FirstName = "Admin",
            LastName = "Admin",
            Email = adminEmail,
            UserName = adminEmail,
            ImageName = ""
        };
        await userManager.CreateAsync(admin, "Admin123!");
        await userManager.AddToRoleAsync(admin, "Admin");
        var testProduct = new Product
        {
            Name = "Test Product",
            Price = 100,
            Image = "test.jpg"
        };
    }
}


app.Run();

