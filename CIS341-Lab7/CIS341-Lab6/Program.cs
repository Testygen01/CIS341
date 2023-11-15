using CIS341_Lab6.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<BlogDbContext>(options =>
       options.UseSqlServer(builder.Configuration.GetConnectionString("BlogDbContext") ?? throw new InvalidOperationException("Connection string 'BlogDbContext' not found.")));

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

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
    name: "blogDefault",
    pattern: "Blog/{id?}",
    defaults: new { Controller = "BlogPost", action = "Details" });
app.MapControllerRoute(
    name: "adminDefault",
    pattern: "Admin",
    defaults: new { Controller = "Admin", action = "Index" });
app.MapControllerRoute(
    name: "createDefault",
    pattern: "Admin/Create",
    defaults: new { Controller = "BlogPost", action = "Create" });
app.MapControllerRoute(
    name: "accountDefault",
    pattern: "Admin/Account",
    defaults: new { Controller ="Admin",  action = "Create" });
app.MapControllerRoute(
    name: "editDefault",
    pattern: "Admin/Edit",
    defaults: new { Controller = "BlogPost", action = "Edit" });
app.MapControllerRoute(
    name: "deleteDefault",
    pattern: "Admin/Delete",
    defaults: new { Controller = "BlogPost", action = "Delete" });

app.Run();
