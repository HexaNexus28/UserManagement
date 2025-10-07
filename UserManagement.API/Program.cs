using Microsoft.EntityFrameworkCore;
using UserManagement.Business.Services;
using UserManagement.Core.Interfaces.Services;
using UserManagement.Core.Mappings;
using UserManagement.Data.Context;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuration de la connexion à la base de données 
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        // Récupère la chaîne de connexion depuis appsettings.json 
        builder.Configuration.GetConnectionString("DefaultConnection"),
        // Configure les options SQL Server 
        sqlServerOptions =>
sqlServerOptions.MigrationsAssembly("UserManagement.Data"))
    // Active les logs détaillés en développement 
    .EnableSensitiveDataLogging(builder.Environment.IsDevelopment())
    .EnableDetailedErrors(builder.Environment.IsDevelopment()));

// 2. Configuration CORS (Cross-Origin Resource Sharing) 
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});
// Enregistrement des services Business 
//builder.Services.AddScoped<IUserService, UserService>();
//builder.Services.AddScoped<IAuthService, AuthService>();
// Configuration d'AutoMapper 
//builder.Services.AddAutoMapper(typeof(UserMappingProfile));

// 3. Ajouter les contrôleurs 
builder.Services.AddControllers();

var app = builder.Build();

// 4. Configuration du pipeline HTTP 
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseCors("AllowAll");
app.UseRouting();
app.UseAuthorization();
app.MapControllers();

app.Run();