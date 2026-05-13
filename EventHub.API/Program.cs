using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using EventHub.BLL;
using EventHub.BLL.Configuration;
using EventHub.DAL;
using EventHub.DAL.Data;
using EventHub.API.Hubs;
using EventHub.Domain;
using EventHub.Domain.Entities;
using EventHub.Domain.Enums;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json.Serialization;
using EventHub.BLL.Services.Implementations;
using EventHub.BLL.Services.Interfaces;
using Microsoft.OpenApi.Models;
using EventHub.API.Services;

var builder = WebApplication.CreateBuilder(args);

// --- 1. إعداد الـ Controllers والـ JSON ---
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// --- 2. إعداد Swagger و SignalR ---
builder.Services.AddEndpointsApiExplorer();

// إعداد Swagger مع زرار الـ Authorize وتصحيح الـ ReferenceType 🔐
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "دخل الـ Token بتاعك هنا بس (من غير كلمة Bearer)"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    // تم التعديل هنا لـ ReferenceType بدلاً من OpenApiType
                    Type = ReferenceType.SecurityScheme, 
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

builder.Services.AddSignalR();

// --- 3. إعداد الـ JWT Authentication ---
var jwtSection = builder.Configuration.GetSection(JwtOptions.SectionName);
var jwtKey = jwtSection["Key"] ?? string.Empty;
if (jwtKey.Length < 32)
    throw new InvalidOperationException("Jwt:Key must be at least 32 characters.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSection["Issuer"] ?? "EventHub.API",
            ValidAudience = jwtSection["Audience"] ?? "EventHub.Client",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            NameClaimType = JwtRegisteredClaimNames.Sub,
            RoleClaimType = ClaimTypes.Role,
            ClockSkew = TimeSpan.FromSeconds(5)
        };
    });

builder.Services.AddAuthorization();

// --- 4. تسجيل الـ Dependency Injection ---
builder.Services.AddDAL(builder.Configuration);
builder.Services.AddBLL(builder.Configuration);

builder.Services.AddScoped<IQRCodeService, QRCodeService>();
builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddScoped<IRealtimeNotifier, SignalRNotifier>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost",
        corsBuilder =>
        {
            corsBuilder.WithOrigins("http://localhost:8081", "http://localhost:5173", "http://localhost:3000")
                   .AllowAnyMethod()
                   .AllowAnyHeader()
                   .AllowCredentials()
                   .WithExposedHeaders("Authorization");
        });

    if (builder.Environment.IsDevelopment())
    {
        options.AddPolicy("AllowAll",
            devBuilder =>
            {
                devBuilder.AllowAnyOrigin()
                       .AllowAnyMethod()
                       .AllowAnyHeader();
            });
    }
});

// --- 5. بناء الـ Application ---
var app = builder.Build();

// --- 6. تنفيذ الـ Database Seeding ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    try
    {
        db.Database.SetCommandTimeout(60); 
        db.Database.EnsureCreated();
        
        // Seed the database with initial data
        await DbInitializer.SeedDatabaseAsync(db);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"--> Database initialization error: {ex.Message}");
    }
}

// --- 7. إعداد الـ Middleware Pipeline ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors("AllowAll");
}
else
{
    app.UseCors("AllowLocalhost");
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<EventAvailabilityHub>("/hubs/event-availability");
app.MapHub<NotificationHub>("/hubs/notifications");

// --- 8. تشغيل التطبيق ---
app.Run();