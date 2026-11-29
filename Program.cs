using Microsoft.EntityFrameworkCore;
using Session02_MVC.BLL;
using Session02_MVC.DAL;

var builder = WebApplication.CreateBuilder(args);

// Add MVC services
builder.Services.AddControllersWithViews();

// Register DbContext with In-Memory Database for immediate demonstration (or easily switched to UseSqlServer)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("ECommerceSession02Db"));

// Register Generic & Custom Repositories in DI container
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

var app = builder.Build();

// Seed initial data for testing
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (!context.Categories.Any())
    {
        context.Categories.AddRange(
            new Category { Name = "Electronics", Description = "Devices, gadgets, and accessories" },
            new Category { Name = "Home & Kitchen", Description = "Home appliances and cookware" },
            new Category { Name = "Books", Description = "Fiction, non-fiction, and textbooks" }
        );
        context.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Categories}/{action=Index}/{id?}");

app.Run();
