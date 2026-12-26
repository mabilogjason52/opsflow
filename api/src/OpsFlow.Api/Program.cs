using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.IdentityModel.Tokens;
using OpsFlow.Api.Services;
using OpsFlow.Application.Interfaces;
using OpsFlow.Application.Patterns.Factory;
using OpsFlow.Application.Patterns.Strategy;
using OpsFlow.Infrastructure.Caching;
using OpsFlow.Infrastructure.Persistence;
using OpsFlow.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// --- Database (EF Core + SQL Server) ---
var sqlConn = builder.Configuration.GetConnectionString("DefaultConnection");
if (!string.IsNullOrWhiteSpace(sqlConn))
{
    builder.Services.AddDbContext<OpsFlowDbContext>(options =>
        options.UseSqlServer(sqlConn));
}

// --- Caching (Upstash Redis in prod, in-memory fallback locally) ---
var redisConn = builder.Configuration.GetConnectionString("Redis");
if (!string.IsNullOrWhiteSpace(redisConn))
{
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = redisConn;
        options.InstanceName = "opsflow:";
    });
}
else
{
    builder.Services.AddDistributedMemoryCache();
}

// --- GoF Decorator: Wrap SqlAnalyticsRepository with CachedAnalyticsRepository ---
builder.Services.AddScoped<SqlAnalyticsRepository>();
builder.Services.AddScoped<IAnalyticsRepository>(sp =>
    new CachedAnalyticsRepository(
        sp.GetRequiredService<SqlAnalyticsRepository>(),
        sp.GetRequiredService<IDistributedCache>()));

// --- GoF Strategy Pattern ---
builder.Services.AddSingleton<IPricingStrategy, StandardPricingStrategy>();
builder.Services.AddSingleton<IPricingStrategy, BulkOrderDiscountStrategy>();
builder.Services.AddSingleton<IPricingStrategy, SeasonalPromoPricingStrategy>();
builder.Services.AddSingleton<PricingContext>();

// --- GoF Factory Pattern ---
builder.Services.AddSingleton<IReportExporter, CsvReportExporter>();
builder.Services.AddSingleton<IReportExporter, JsonReportExporter>();
builder.Services.AddSingleton<IReportExporterFactory, ReportExporterFactory>();

// --- JWT Authentication & RBAC ---
builder.Services.AddSingleton<JwtTokenService>();
var jwtKey = builder.Configuration["Jwt:Key"] ?? "dev-only-secret-key-change-in-production-32chars!";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "https://localhost:5001",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "http://localhost:3000",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
builder.Services.AddAuthorization();

// --- CORS (Next.js / Vercel) ---
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:3000" };
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("FrontendPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
