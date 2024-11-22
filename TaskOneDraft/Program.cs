using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskOneDraft.Areas.Identity.Data;
using TaskOneDraft.Validators; // Import the namespace where ClaimsValidator resides

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("ApplicationDbContextConnection")
                       ?? throw new InvalidOperationException("Connection string 'ApplicationDbContextConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

// Configure Identity services with role support
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false; // Set to false to skip email confirmation
    options.Password.RequireDigit = false; // Adjust as necessary for your password policy
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6; // Adjust to fit "admin123"
})
    .AddRoles<IdentityRole>()  // Adding roles to Identity
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Add services to the container
builder.Services.AddControllersWithViews()
                .AddFluentValidation(fv =>
                {
                    // Register FluentValidation and the ClaimsValidator
                    fv.RegisterValidatorsFromAssemblyContaining<ClaimsValidator>();
                    fv.DisableDataAnnotationsValidation = true; // Optional: Disable built-in validation
                });

builder.Services.AddRazorPages(); // For Razor pages

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // Ensure authentication is enabled
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages(); // To allow register and login to work

// Seed the Admin role and user
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    await CreateAdminUser(userManager, roleManager);
}

app.Run();

async Task CreateAdminUser(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
{
    // Define the roles you want to create
    string[] roleNames = { "Admin", "Lecturer", "Programme Coordinator", "Academic Manager" };

    foreach (var roleName in roleNames)
    {
        // Ensure each role exists
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
            if (!roleResult.Succeeded)
            {
                throw new Exception($"Failed to create {roleName} role.");
            }
        }
    }

    const string adminEmail = "admin@gmail.com";
    const string adminPassword = "admin123";

    // Check if the admin user exists
    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        var user = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail
        };

        var userResult = await userManager.CreateAsync(user, adminPassword);
        if (userResult.Succeeded)
        {
            // Add the user to the Admin role
            var roleResult = await userManager.AddToRoleAsync(user, "Admin");
            if (!roleResult.Succeeded)
            {
                throw new Exception($"Failed to add {adminEmail} to the Admin role.");
            }
        }
        else
        {
            throw new Exception($"Failed to create user {adminEmail}: {string.Join(", ", userResult.Errors.Select(e => e.Description))}");
        }
    }
}
