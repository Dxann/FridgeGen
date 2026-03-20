using System.Text;
using FridgeGen.API.Middleware;
using FridgeGen.API.Authorization;
using FridgeGen.Application;
using FridgeGen.Application.Services;
using FridgeGen.Infrastructure;
using FridgeGen.Infrastructure.Data;
using FridgeGen.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.FileProviders;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Configure URLs to listen on all interfaces
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(8080);
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Register email services
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("Smtp"));
builder.Services.Configure<ConfirmationSettings>(builder.Configuration.GetSection("EmailConfirmation"));
builder.Services.AddSingleton<IEmailService, EmailService>();
builder.Services.AddSingleton<IConfirmationCodeService, ConfirmationCodeService>();

builder.Services.AddControllers().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});

var jwtSecret = builder.Configuration["Jwt:SecretKey"] ?? builder.Configuration["JWT_SECRET"] ?? "FridgeGen-SuperSecretKey-ChangeInProduction-Min32Chars";
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateIssuer = false,
            ValidateAudience = false,
            ClockSkew = TimeSpan.Zero
        };
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = ctx =>
            {
                var token = ctx.Request.Query["access_token"].FirstOrDefault()
                    ?? ctx.Request.Headers.Authorization.FirstOrDefault()?.Replace("Bearer ", "");
                if (!string.IsNullOrEmpty(token))
                    ctx.Token = token;
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(builder.Configuration["Cors:Origins"]?.Split(',') ?? new[] { "http://localhost:5173", "http://localhost:3000" })
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Admin", policy =>
    {
        // Admin authentication is validated by AdminAuthMiddleware + AdminAuthorizeAttribute.
        // Do not require JWT-authenticated user here, otherwise adminToken requests will be blocked.
        policy.RequireAssertion(_ => true);
    });
});

builder.Services.AddSingleton<IAuthorizationHandler, FridgeGen.API.Authorization.AdminRequirementHandler>();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "FridgeGen API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "JWT",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement { { new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }, Array.Empty<string>() } });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
 
    try
    {
        var pending = await db.Database.GetPendingMigrationsAsync();
        Console.WriteLine($"EF pending migrations: {string.Join(", ", pending)}");
        await db.Database.MigrateAsync();
        Console.WriteLine("EF migrations applied successfully.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"EF migrations failed: {ex.Message}");
        throw;
    }
    
    // ✅ ПОТОМ сиды (с обработкой ошибок)
    // try
    // {
    //     await SeedData.InitializeAsync(db, app.Configuration);
    // }
    // catch (Exception ex)
    // {
    //     // Логируем, но НЕ валим приложение
    //     Console.WriteLine($"SeedData failed: {ex.Message}");
    // }
}


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseStaticFiles();

var uploadsPath = builder.Configuration["FileStorage:Path"]
                  ?? builder.Configuration["FILE_STORAGE_PATH"]
                  ?? Path.Combine(Directory.GetCurrentDirectory(), "uploads");

if (!Path.IsPathRooted(uploadsPath))
{
    uploadsPath = Path.GetFullPath(uploadsPath);
}

Directory.CreateDirectory(uploadsPath);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/uploads"
});
app.UseAuthentication();
app.UseMiddleware<FridgeGen.API.Middleware.JwtUserIdMiddleware>();
app.UseWhen(
    context => context.Request.Path.StartsWithSegments("/api/admin") &&
               !context.Request.Path.StartsWithSegments("/api/admin/auth"),
    app => app.UseMiddleware<FridgeGen.API.Middleware.AdminAuthMiddleware>()
);

app.UseAuthorization();

app.UseMiddleware<FridgeGen.API.Middleware.MaintenanceModeMiddleware>();

// Add request logging
app.Use(async (context, next) =>
{
    Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");
    await next(context);
});

app.MapControllers();

// Health check endpoint
app.MapGet("/health", () => Results.Ok("API is running"));

app.Run();
