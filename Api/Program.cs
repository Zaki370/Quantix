using Api;
using Api.Extensions;
using Api.Middleware;
using Api.RateLimit;
using Api.Security;
using Application.Common.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Swagger mit JWT Support
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Quantix API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    c.CustomSchemaIds(type => type.FullName);
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// Add Application and Infrastructure
builder.Services.AddApiServices(builder.Configuration);
builder.Services.AddLogging();

// JWT AUTH
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    var secretBytes = Convert.FromBase64String(builder.Configuration["Jwt:Secret"]!);

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(secretBytes),
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
        RoleClaimType = ClaimTypes.Role
    };

    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            if (context.Exception is SecurityTokenExpiredException)
            {
                context.Response.StatusCode = 401;
                context.Response.Headers.Add("Token-Expired", "true");
            }
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();

// RateLimit Settings Loader
builder.Services.AddScoped<RateLimitSettingsLoader>();

var app = builder.Build();

// Startup Tasks
using (var scope = app.Services.CreateScope())
{
    var startup = scope.ServiceProvider.GetRequiredService<StartupTasks>();
    await startup.RunAllAsync();
}

// License Cache Warmup
using (var scope = app.Services.CreateScope())
{
    var licenseService = scope.ServiceProvider.GetRequiredService<ILicenseService>();
    bool valid = await licenseService.IsLicenseValidAsync();
    Console.WriteLine($"License valid preloaded: {valid}");
}

// Health
app.MapGet("/health", () => Results.Ok(new { status = "OK" }));

// ============================================================
// PIPELINE — KORREKT SORTIERT
// ============================================================

// 1. CORS — GANZ OBEN
app.UseCors("AllowFrontend");

// 2. OPTIONS immer durchlassen (verhindert Preflight‑Blocker)
app.Use(async (context, next) =>
{
    if (context.Request.Method == "OPTIONS")
    {
        context.Response.StatusCode = 200;
        return;
    }
    await next();
});

// 3. Exception Handling
app.UseMiddleware<ApiErrorHandlingMiddleware>();

// 4. Rate Limiting
app.UseMiddleware<RateLimitMiddleware>();

// 5. Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 6. Routing
app.UseRouting();

// 7. HTTPS + Static Files
app.UseHttpsRedirection();
app.UseStaticFiles();

// 8. Authentication
app.UseAuthentication();

// 9. Permission Middleware
app.UseMiddleware<PermissionMiddleware>();

// 10. Authorization
app.UseAuthorization();

// 11. Setup Restriction
app.UseMiddleware<SetupRestrictionMiddleware>();

// 12. Controllers
app.MapControllers();

// 13. SPA Fallback
app.MapFallbackToFile("index.html");

app.Run();
