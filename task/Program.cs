using BLL.Helpers;
using BLL.Services;
using BLL.Services.Interfaces;
using DAL.Context;
using DAL.Models;
using DAL.Repositories;
using DAL.Repositories.Interfaces;
using DAL.Repositories.UnitOfWork;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.AspNetCore.Routing.Constraints;
using Microsoft.EntityFrameworkCore;
using Serilog;


var builder = WebApplication.CreateBuilder(args);





// ----------------------------------Serilog Configuration---------------------------------

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration) 
    .Enrich.FromLogContext() // معناها إن كل لوج هيحتوي على معلومات إضافية زي أسم الموظف
    .CreateLogger();

builder.Host.UseSerilog(); // ---------------- Replace default logger with Serilog
// ----------------------------------------------------------------------------------------



// Add services to the container
builder.Services.AddControllersWithViews();




// ------------------ DAL ------------------
builder.Services.AddDbContext<websiteContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<LogHelper>();
builder.Services.AddScoped<FileHelper>();

// ------------------ BLL ------------------
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IManagerService, ManagerService>();
builder.Services.AddScoped<IAssignTaskService, AssignTaskService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IActivityLogService, ActivityLogService>();
    

// ------------------ Common ------------------
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<FileHelper>(); //--------- Add helpers to the container
builder.Services.AddSingleton<task.Services.INavigationContextService, task.Services.NavigationContextService>();





// Session Service
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});





// -------------- Configure Identity options ------------------
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/User/Login";            
    options.AccessDeniedPath = "/Home/AccessDenied";
});

// Add Identity
builder.Services.AddIdentity<User, IdentityRole>()
    .AddEntityFrameworkStores<websiteContext>()
    .AddDefaultTokenProviders();
//----------------------------------------------------------------------------------------



builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false; // 👈 ده اللي يوقف المشكلة
    options.Password.RequiredLength = 3;
});



var app = builder.Build();










// ------------------- Seed Roles & Users (Alternative) -------------------
using (var scope = app.Services.CreateScope())
{
    await DbInitializer.SeedRolesAndUsers(scope.ServiceProvider);
}
//----------------------------------------------------------------------------------------





// ------------------------------------------ Middleware --------------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

// Global Error Handling Middleware
app.UseMiddleware<task.Middleware.ErrorHandlingMiddleware>();
//----------------------------------------------------------------------------------------









// ----------------------------------------- Routes --------------------------------
app.MapControllerRoute(
    name: "Login",
    pattern: "{controller=User}/{action=Login}/{id?}");

app.MapControllerRoute(
    name: "Default",
    pattern: "{controller}/{action}/{id?}",
    defaults: new { action = "Index" },
    constraints: new { Id = new IntRouteConstraint() });
//----------------------------------------------------------------------------------------




app.Run();

