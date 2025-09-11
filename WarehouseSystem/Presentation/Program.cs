using Application.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Presentation.Middleware;
using System.Text;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

QuestPDF.Settings.License = LicenseType.Community;

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddMemoryCache();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.BootstrapApplication();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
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
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});

// Dynamically add authorization policies for each permission
builder.Services.AddSingleton<IAuthorizationHandler, Presentation.Authorization.HasPermissionHandler>();
builder.Services.AddAuthorization(options =>
{
    var permissions = typeof(Domain.Constants.Permissions)
        .GetNestedTypes()
        .SelectMany(type => type.GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static))
        .Where(field => field.IsLiteral && !field.IsInitOnly)
        .Select(field => (string)field.GetValue(null)!)
        .ToList();

    foreach (var permission in permissions)
    {
        options.AddPolicy(permission, policy =>
            policy.Requirements.Add(new Presentation.Authorization.HasPermissionRequirement(permission)));
    }
});


var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Add UseAuthentication before UseAuthorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Seed the database with a default admin user if no users exist
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var usersRepository = services.GetRequiredService<Infrastructure.Repositories.Interfaces.IUsersRepository>();
    var users = await usersRepository.GetAllAsync();
    if (!users.Any())
    {
        var allPermissions = typeof(Domain.Constants.Permissions)
            .GetNestedTypes()
            .SelectMany(type => type.GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static))
            .Where(field => field.IsLiteral && !field.IsInitOnly)
            .Select(field => (string)field.GetValue(null)!)
            .ToList();

        var adminUser = new Domain.Models.User
        {
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            Role = "Admin",
            Permissions = string.Join(",", allPermissions)
        };
        await usersRepository.AddAsync(adminUser);
        Console.WriteLine("Default admin user created with all permissions.");
    }
}


app.Run();
