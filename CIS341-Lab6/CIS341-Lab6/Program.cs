using Microsoft.EntityFrameworkCore;
using CIS341_Lab6.Data;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

//Add DbContext to the service container
builder.Services.AddDbContext<BlogPostContext>(options =>
                   options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")).LogTo(Console.WriteLine));
var app = builder.Build();

//Create Scope to retrieve the DbContext service
using (var scope = app.Services.CreateScope())
{
    //serviice provider for the scope
    var services = scope.ServiceProvider;
    try
    {
        //Get DbContext from Service Provider
        var context = services.GetRequiredService<BlogPostContext>();
        //Initialize the Db
        DbInitializer.Initialize(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occured creating the Database.");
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
    name: "postDetails",
    pattern: "Posts/{id?}",
    defaults: new { Controller = "Posts", action = "Details" });
app.MapControllerRoute(
    name: "adminDefault",
    pattern: "Admin",
    defaults: new { Controller = "Admin", action = "Index" });
app.MapControllerRoute(
    name: "createDefault",
    pattern: "Admin/Create",
    defaults: new { Controller = "Posts", action = "Create" });
app.MapControllerRoute(
    name: "editDefault",
    pattern: "Admin/Edit",
    defaults: new { Controller = "Posts", action = "Edit" });
app.MapControllerRoute(
    name: "deleteDefault",
    pattern: "Admin/Delete",
    defaults: new { Controller = "Posts", action = "Delete" });
app.Run();
