using InventoryIntelligence.Domain.Constants;
using InventoryIntelligence.Domain.Entities;
using InventoryIntelligence.Infrastructure.Identity;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace InventoryIntelligence.Infrastructure.Data;

public static class InitialiserExtensions
{
    public static async Task InitialiseDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var initialiser = scope.ServiceProvider.GetRequiredService<ApplicationDbContextInitialiser>();

        await initialiser.InitialiseAsync();
        await initialiser.SeedAsync();
    }
}

public class ApplicationDbContextInitialiser
{
    private readonly ILogger<ApplicationDbContextInitialiser> _logger;
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public ApplicationDbContextInitialiser(ILogger<ApplicationDbContextInitialiser> logger, ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _logger = logger;
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task InitialiseAsync()
    {
        try
        {
            // Apply pending migrations
            await _context.Database.MigrateAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initialising the database.");
            throw;
        }
    }

    public async Task SeedAsync()
    {
        try
        {
            await TrySeedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }

    public async Task TrySeedAsync()
    {
        // Default roles
        var administratorRole = new IdentityRole(Roles.Administrator);

        if (_roleManager.Roles.All(r => r.Name != administratorRole.Name))
        {
            await _roleManager.CreateAsync(administratorRole);
        }

        // Default users
        var administrator = new ApplicationUser { UserName = "administrator@localhost", Email = "administrator@localhost" };

        if (_userManager.Users.All(u => u.UserName != administrator.UserName))
        {
            await _userManager.CreateAsync(administrator, "Administrator1!");
            if (!string.IsNullOrWhiteSpace(administratorRole.Name))
            {
                await _userManager.AddToRolesAsync(administrator, new [] { administratorRole.Name });
            }
        }

        // Default data
        // Seed, if necessary
        if (!_context.TodoLists.Any())
        {
            _context.TodoLists.Add(new TodoList
            {
                Title = "Todo List",
                Items =
                {
                    new TodoItem { Title = "Make a todo list 📃" },
                    new TodoItem { Title = "Check off the first item ✅" },
                    new TodoItem { Title = "Realise you've already done two things on the list! 🤯"},
                    new TodoItem { Title = "Reward yourself with a nice, long nap 🏆" },
                }
            });

            await _context.SaveChangesAsync();
        }

        // Seed Inventory Intelligence demo data
        if (!_context.Catalogs.Any())
        {
            var demoCatalog = new Catalog
            {
                Name = "Retail Products Demo",
                Description = "Demo catalog with sample retail products for testing object detection",
                IsActive = true
            };

            _context.Catalogs.Add(demoCatalog);
            await _context.SaveChangesAsync();

            // Add sample products matching COCO classes
            var products = new[]
            {
                new Product { CatalogId = demoCatalog.Id, Sku = "BTL-001", Name = "Water Bottle", Category = "bottle" },
                new Product { CatalogId = demoCatalog.Id, Sku = "CUP-001", Name = "Coffee Cup", Category = "cup" },
                new Product { CatalogId = demoCatalog.Id, Sku = "CHR-001", Name = "Office Chair", Category = "chair" },
                new Product { CatalogId = demoCatalog.Id, Sku = "KBD-001", Name = "Wireless Keyboard", Category = "keyboard" },
                new Product { CatalogId = demoCatalog.Id, Sku = "MOU-001", Name = "Ergonomic Mouse", Category = "mouse" },
                new Product { CatalogId = demoCatalog.Id, Sku = "LAP-001", Name = "Business Laptop", Category = "laptop" },
                new Product { CatalogId = demoCatalog.Id, Sku = "PHN-001", Name = "Smartphone", Category = "cell phone" },
                new Product { CatalogId = demoCatalog.Id, Sku = "BAG-001", Name = "Laptop Backpack", Category = "backpack" },
                new Product { CatalogId = demoCatalog.Id, Sku = "UMB-001", Name = "Travel Umbrella", Category = "umbrella" },
                new Product { CatalogId = demoCatalog.Id, Sku = "BOK-001", Name = "Notebook Journal", Category = "book" }
            };

            _context.Products.AddRange(products);
            await _context.SaveChangesAsync();
        }
    }
}
