using Cinema.Data;
using Cinema.Models;
using Cinema.Repository;
using Cinema.Repository.IRepository;
using Cinema.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Stripe;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(option => option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))); // ⁄‘«‰ dbcontext

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>(); // «·„»œ« «·Œ«„” solid   
builder.Services.AddScoped<IMovieRepository, MovieRepository>(); // «·„»œ« «·Œ«„” solid   
builder.Services.AddScoped<ICinemaRepository, CinemaRepository>(); // «·„»œ« «·Œ«„” solid   
builder.Services.AddScoped<IActorRepository, ActorRepository>(); // «·„»œ« «·Œ«„” solid   
builder.Services.AddScoped<IShoppingCartRepository, ShoppingCartRepository>(); // «·„»œ« «·Œ«„” solid   
builder.Services.AddIdentity<ApplicationUser, IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();// «·„»œ« «·Œ«„” 



builder.Services.Configure<StripeSettings>(builder.Configuration.GetSection("Stripe"));
StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"]; // stripe 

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
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
