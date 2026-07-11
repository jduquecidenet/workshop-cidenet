using Api.Endpoints;
using Api.Security;
using Application.Abstractions;
using Application.Auditing;
using Application.Auth;
using Application.Maintenance;
using Application.Permissions;
using Application.Users;
using Infrastructure.Persistence;
using Infrastructure.Security;
using Infrastructure.Time;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// Serializa los enums como texto (ej. "Admin", "Active") en vez de números.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));

const string FrontendCorsPolicy = "frontend";
builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
        policy.WithOrigins(
                builder.Configuration["FRONTEND_URL"] ?? "http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? Environment.GetEnvironmentVariable("CONNECTION_STRING")
    ?? "Host=localhost;Port=5432;Database=workshop_cidenet;Username=postgres;Password=postgres";

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

// Registro de la capa de aplicación e infraestructura del módulo de usuarios.
builder.Services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddScoped<IUserRepository, EfUserRepository>();
builder.Services.AddScoped<IRoleRepository, EfRoleRepository>();
builder.Services.AddScoped<ISessionRepository, EfSessionRepository>();
builder.Services.AddScoped<IPermissionService, EfPermissionService>();
builder.Services.AddScoped<IPermissionRepository, EfPermissionRepository>();
builder.Services.AddScoped<IAuditLog, EfAuditLog>();
builder.Services.AddScoped<IAuditQuery, EfAuditQuery>();
builder.Services.AddScoped<ILoginThrottleRepository, EfLoginThrottleRepository>();
builder.Services.AddScoped<PermissionMatrixService>();
builder.Services.AddScoped<LoginThrottleService>();
builder.Services.AddScoped<AuditReportService>();
builder.Services.AddScoped<IMaintenanceRepository, EfMaintenanceRepository>();
builder.Services.AddScoped<RetentionService>();
builder.Services.AddScoped<CreateUserService>();
builder.Services.AddScoped<ListUsersService>();
builder.Services.AddScoped<EditUserService>();
builder.Services.AddScoped<ChangeUserStatusService>();
builder.Services.AddScoped<DeleteUserService>();
builder.Services.AddScoped<ResetPasswordService>();
builder.Services.AddScoped<SessionService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ChangePasswordService>();

// Usuario autenticado de la petición (scoped): lo puebla el middleware de sesión.
builder.Services.AddScoped<CurrentUser>();
builder.Services.AddScoped<ICurrentUser>(sp => sp.GetRequiredService<CurrentUser>());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors(FrontendCorsPolicy);

// Autenticación por cookie de sesión + gate de cambio de contraseña obligatorio.
app.UseMiddleware<SessionAuthenticationMiddleware>();
app.UseMiddleware<ForcedPasswordChangeMiddleware>();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
    .WithName("HealthCheck");

app.MapAuthEndpoints();
app.MapUsersEndpoints();
app.MapPermissionsEndpoints();

// Aplica la migración y siembra los datos de referencia (roles, matriz de permisos
// base y el primer Admin) al arrancar. En entorno de test no se toca la base real.
if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DatabaseSeeder.SeedAsync(db);
}

app.Run();

public partial class Program
{
}
