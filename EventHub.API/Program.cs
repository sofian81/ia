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
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            NameClaimType = JwtRegisteredClaimNames.Sub,
            RoleClaimType = ClaimTypes.Role
        };
    });

builder.Services.AddAuthorization();

// --- 4. تسجيل الـ Dependency Injection ---
builder.Services.AddDAL(builder.Configuration);
builder.Services.AddBLL(builder.Configuration);

builder.Services.AddScoped<IQRCodeService, QRCodeService>();
builder.Services.AddScoped<ITicketService, TicketService>();

// --- 5. بناء الـ Application ---
var app = builder.Build();

// --- 6. تنفيذ الـ Migrations وبيانات الـ Admin التلقائية ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var myEmail = "sufian@example.com";
    
    // زيادة الـ Timeout لتجنب الـ SQL Timeout Error
    db.Database.SetCommandTimeout(60); 

    if (!db.Users.Any(u => u.Email == myEmail))
    {
        db.Users.Add(new User
        {
            Id = Guid.NewGuid().ToString(),
            FirstName = "Sufian",
            LastName = "Admin",
            Email = myEmail,
            Password = "3526036", 
            ApplyAs = UserRole.Admin,
            Status = AccountStatus.Approved
        });
        db.SaveChanges();
    }
}

// --- 7. إعداد الـ Middleware Pipeline ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<EventAvailabilityHub>("/hubs/event-availability");

// --- 8. تشغيل التطبيق ---
app.Run();