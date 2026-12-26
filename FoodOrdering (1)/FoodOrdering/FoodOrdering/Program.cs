using FoodOrdering.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Use a temporary signing key for the local lab unless a key is configured.
if (string.IsNullOrWhiteSpace(builder.Configuration["Jwt:Key"]))
{
    builder.Configuration["Jwt:Key"] = Convert.ToBase64String(
        System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
}

builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = context =>
        new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(
            ResultHelper.Failure<string>("Check the request fields and values."));
});

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

// Create the database on first run. Existing tables are left unchanged.
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();

    // Add each sample once and keep existing prices and uploaded photos.
    var samples = new Food[]
    {
        new Food { Name = "Veg Pizza", Price = 250, Description = "Cheese, peppers, olives and sweet corn.", ImageFilename = "veg-pizza.jpg" },
        new Food { Name = "Veg Burger", Price = 120, Description = "Crispy potato patty with lettuce and tomato.", ImageFilename = "veg-burger.jpg" },
        new Food { Name = "Veg Biryani", Price = 180, Description = "Spiced basmati rice with vegetables, mint and cashews.", ImageFilename = "veg-biryani.jpg" },
        new Food { Name = "Paneer Butter Masala", Price = 220, Description = "Paneer in a creamy tomato gravy.", ImageFilename = "paneer-butter-masala.jpg" }
    };

    foreach (var sample in samples)
    {
        var existing = dbContext.Foods.FirstOrDefault(f => f.Name == sample.Name);
        if (existing == null)
            dbContext.Foods.Add(sample);
        else if (string.IsNullOrWhiteSpace(existing.ImageFilename))
            existing.ImageFilename = sample.ImageFilename;
    }
    dbContext.SaveChanges();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
