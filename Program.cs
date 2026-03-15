using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using todo.Models;
using todo.Services;

var builder = WebApplication.CreateBuilder(args);

const string httpUrl = "http://localhost:5080";
const string httpsUrl = "https://localhost:7080";
builder.WebHost.UseUrls(httpUrl, httpsUrl);

// ── 1. MongoDB ────────────────────────────────────────────────────────────────
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDb"));

builder.Services.AddSingleton<TodoService>();
builder.Services.AddSingleton<UserService>();

// ── 2. Authentification JWT ───────────────────────────────────────────────────
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key manquant dans appsettings.json");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = builder.Configuration["Jwt:Issuer"],
            ValidAudience            = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey         = new SymmetricSecurityKey(
                                           Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// ── 3. Controllers ────────────────────────────────────────────────────────────
builder.Services.AddControllers();

// ── 4. Swagger ────────────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// ── 5. CORS ───────────────────────────────────────────────────────────────────
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

// ─────────────────────────────────────────────────────────────────────────────
var app = builder.Build();

app.Lifetime.ApplicationStarted.Register(() =>
{
    app.Logger.LogInformation("OpenAPI HTTP: {OpenApiUrl}", $"{httpUrl}/openapi/v1.json");
    app.Logger.LogInformation("OpenAPI HTTPS: {OpenApiUrl}", $"{httpsUrl}/openapi/v1.json");
    app.Logger.LogInformation("Swagger UI HTTP: {SwaggerUrl}", $"{httpUrl}/swagger");
    app.Logger.LogInformation("Swagger UI HTTPS: {SwaggerUrl}", $"{httpsUrl}/swagger");
});

app.MapOpenApi();
app.MapScalarApiReference("/swagger");

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();