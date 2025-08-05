using AutoMapper;
using Backend.Data;
using Backend.Mappings;
using Backend.Repositories;
using Backend.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

// Add API Key configuration
builder.Configuration["ApiKey"] = "";

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

// --- SERVİSLERİ EKLEME (Dependency Injection) ---

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.WithOrigins(
                              "http://localhost:3000",    // React frontend
                              "http://localhost:5173",    // Vite frontend (if used)
                              "http://localhost:5001",    // AI Engine
                              "https://localhost:5001"    // AI Engine (HTTPS)
                          )
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                      });
});

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseOracle(configuration.GetConnectionString("OracleDbConnection")));

builder.Services.AddScoped(p =>
    p.GetRequiredService<IDbContextFactory<ApplicationDbContext>>().CreateDbContext());

builder.Services.AddSingleton(provider => new MapperConfiguration(cfg =>
{
    cfg.AddProfile(new AutoMapperProfiles());
}).CreateMapper());

// Repository ve Diğer Servisleri Kaydetme
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IFilmRepository, FilmRepository>();
builder.Services.AddScoped<IPuanRepository, PuanRepository>();
builder.Services.AddScoped<Backend.Repositories.IWatchlistRepository, Backend.Repositories.WatchlistRepository>();
builder.Services.AddScoped<IWatchlistService, WatchlistService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IPuanService, PuanService>();
builder.Services.AddScoped<IDataForTrainingService, DataForTrainingService>();
builder.Services.AddScoped<IRecommendationService, RecommendationService>();

// HttpClient yapılandırmaları
builder.Services.AddHttpClient();

// TMDb servisi için HttpClient yapılandırması
builder.Services.AddHttpClient<ITmdbService, TmdbService>(client =>
{
    client.BaseAddress = new Uri(configuration["TMDb:BaseUrl"]);
});

// JWT (Authentication) ayarlarını ekliyoruz
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = configuration["Jwt:Issuer"],
            ValidAudience = configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]))
        };
    });

// Swagger/OpenAPI ayarlarını ekliyoruz
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Backend", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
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
            new string[] {}
        }
    });
});

var app = builder.Build();

// --- HTTP REQUEST PIPELINE'INI YAPILANDIRMA ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors(MyAllowSpecificOrigins);
app.UseAuthentication();
app.UseAuthorization();

// Add middleware to check API key for specific endpoints
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/api/dataexport"))
    {
        var apiKey = context.Request.Headers["X-API-KEY"].FirstOrDefault();
        var validApiKey = builder.Configuration["ApiKey"];

        if (apiKey != validApiKey)
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Invalid API Key");
            return;
        }
    }
    await next();
});

app.MapControllers();
app.Run();