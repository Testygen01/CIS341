using CIS341_Lab6.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using CIS341_Lab6.Areas.Identity.Data;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

//Add services to the container.
builder.Services.AddDbContext<BlogDbContext>(options =>
       options.UseSqlServer(builder.Configuration.GetConnectionString("BlogDbContext") ?? throw new InvalidOperationException("Connection string 'BlogDbContext' not found.")));
builder.Services.AddDbContext<Authentication_context>(options =>
       options.UseSqlServer(builder.Configuration.GetConnectionString("Authentication_contextConnection") ?? throw new InvalidOperationException("Connection string 'Authentication_context' not found.")));

// Add common Identity services (login, registration, etc.)
builder.Services.AddDefaultIdentity<AuthUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>() //Add role-based services
    .AddEntityFrameworkStores<Authentication_context>();
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

//Add authorization service and the admin user policy
builder.Services.AddAuthorization(options =>
{
    //Add global authentication requirement for the app
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

var app = builder.Build();

// Initialize roles
await InitializeRoles(app.Services);

//Scope to retrieve DbContext
using (var scope = app.Services.CreateScope())
{
    //service provider for the scope
    var services = scope.ServiceProvider;
    try
    {
        //Get DbContext from the service provider
        var context = services.GetRequiredService<BlogDbContext>();
        //Initialize the db
        DbInitializer.Initialize(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Error occured when creating the Db.");
    }
}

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

app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{Controller = Home}/{action = Index}/{id?}");
app.Run();

async Task InitializeRoles(IServiceProvider serviceProvider)
{
    using var scope = serviceProvider.CreateScope();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AuthUser>>();
    var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

    // Define roles
    string[] roleNames = { "Admin", "Member" };
    foreach (var roleName in roleNames)
    {
        //ensure that the role does not exists
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            //create the roles and seed them to the database
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    //fetch admin data from configuration file
    var adminCredentials = configuration.GetSection("AdminCredentials");
    var adminEmail = adminCredentials["Email"];
    var adminPassword = adminCredentials["Password"];

    //Find the user with the admin email
    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    //check if the user exists
    if (adminUser == null)
    {
        //Create the admin user
        adminUser = new AuthUser 
        {
            UserName = adminEmail, 
            Email = adminEmail 
        };

        var createAdminUser = await userManager.CreateAsync(adminUser, adminPassword);
        if (createAdminUser.Succeeded)
        {
            //tie the new user to the role
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}