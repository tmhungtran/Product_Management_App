using ProductManagementApp.Interfaces;
using ProductManagementApp.Services;
using ProductManagementApp.Services.Discounts;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// 1. Đăng ký Business Service
builder.Services.AddScoped<IProductService, ProductService>();

// 2. Đăng ký CÁC Chiến lược giảm giá (Strategy Pattern)
// ASP.NET Core hỗ trợ inject IEnumerable<IDiscountStrategy> cực mạnh
builder.Services.AddScoped<IDiscountStrategy, DefaultDiscount>();
builder.Services.AddScoped<IDiscountStrategy, ClearanceDiscount>();
builder.Services.AddScoped<IDiscountStrategy, VipDiscount>();
builder.Services.AddScoped<IDiscountStrategy, FlashSaleDiscount>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}");

app.Run();