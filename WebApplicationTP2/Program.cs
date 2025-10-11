using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApplicationTP2.Models;
using WebApplicationTP2.Models.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configuration de la base de données
builder.Services.AddDbContextPool<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ProductDBConnection")));

// Configuration des repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
// Dans Program.cs, ajouter ces lignes :
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
// Configuration d'Identity avec options personnalisées
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    // Configuration des options de mot de passe
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false; // Pas de caractères spéciaux obligatoires
    options.Password.RequireUppercase = false;       // Pas de majuscules obligatoires
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;

    // Configuration des options de verrouillage
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // Configuration des options utilisateur
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// Configuration des cookies
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true;
});

var app = builder.Build();

// Configuration du pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// IMPORTANT: Authentication avant Authorization
app.UseAuthentication();
app.UseAuthorization();

// Initialisation des rôles et de l'administrateur par défaut
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        // Créer les rôles s'ils n'existent pas
        await CreateRoles(roleManager);

        // Créer l'administrateur par défaut
        await CreateDefaultAdmin(userManager);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Une erreur est survenue lors de l'initialisation des rôles et de l'administrateur.");
    }
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

// Méthode pour créer les rôles
async Task CreateRoles(RoleManager<IdentityRole> roleManager)
{
    string[] roleNames = { "Admin", "Manager", "User" };

    foreach (var roleName in roleNames)
    {
        var roleExist = await roleManager.RoleExistsAsync(roleName);
        if (!roleExist)
        {
            // Créer le rôle s'il n'existe pas
            await roleManager.CreateAsync(new IdentityRole(roleName));
            Console.WriteLine($"Rôle '{roleName}' créé avec succès.");
        }
        else
        {
            Console.WriteLine($"Rôle '{roleName}' existe déjà.");
        }
    }
}

// Méthode pour créer l'administrateur par défaut
async Task CreateDefaultAdmin(UserManager<IdentityUser> userManager)
{
    string adminEmail = "admin@test.com";
    string adminPassword = "Admin123!";

    // Vérifier si l'admin existe déjà
    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        // Créer le nouvel utilisateur admin
        var user = new IdentityUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        // Créer l'utilisateur
        var createUserResult = await userManager.CreateAsync(user, adminPassword);

        if (createUserResult.Succeeded)
        {
            // Ajouter le rôle Admin à l'utilisateur
            await userManager.AddToRoleAsync(user, "Admin");
            Console.WriteLine($"Administrateur '{adminEmail}' créé avec succès.");
        }
        else
        {
            Console.WriteLine("Erreur lors de la création de l'administrateur :");
            foreach (var error in createUserResult.Errors)
            {
                Console.WriteLine($" - {error.Description}");
            }
        }
    }
    else
    {
        Console.WriteLine($"Administrateur '{adminEmail}' existe déjà.");

        // S'assurer que l'admin a le rôle Admin
        if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
            Console.WriteLine($"Rôle Admin ajouté à l'administrateur '{adminEmail}'.");
        }
    }
}