
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Netflix.API.Data;
using Netflix.API.Models;
using Netflix.API.Repositories.CardData;
using Netflix.API.Repositories.ContentGenres;
using Netflix.API.Repositories.Contents;
using Netflix.API.Repositories.Episodes;
using Netflix.API.Repositories.Genres;
using Netflix.API.Repositories.Payments;
using Netflix.API.Repositories.Profiles;
using Netflix.API.Repositories.RefreshTokens;
using Netflix.API.Repositories.SubscriptionPlans;
using Netflix.API.Repositories.Users;
using Netflix.API.Repositories.UserSubscriptions;
using Netflix.API.Repositories.WatchHistory;
using Netflix.API.Repositories.Watchlist;
using Netflix.API.Services.ContentGenres;
using Netflix.API.Services.Contents;
using Netflix.API.Services.Episodes;
using Netflix.API.Services.Genres;
using Netflix.API.Services.Jwt;
using Netflix.API.Services.Payments;
using Netflix.API.Services.Profiles;
using Netflix.API.Services.SubscriptionPlans;
using Netflix.API.Services.Users;
using Netflix.API.Services.UserSubscriptions;
using Netflix.API.Services.WatchHistory;
using Netflix.API.Services.Watchlist;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Repositories
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<ProfileRepository>();
builder.Services.AddScoped<RefreshTokenRepository>();
builder.Services.AddScoped<SubscriptionPlanRepository>();
builder.Services.AddScoped<UserSubscriptionRepository>();
builder.Services.AddScoped<CardDataRepository>();
builder.Services.AddScoped<PaymentRepository>();
builder.Services.AddScoped<ContentRepository>();
builder.Services.AddScoped<ContentGenreRepository>();
builder.Services.AddScoped<GenreRepository>();
builder.Services.AddScoped<GenreRepository>();
builder.Services.AddScoped<ContentGenreRepository>();
builder.Services.AddScoped<WatchlistRepository>();
builder.Services.AddScoped<EpisodeRepository>();
builder.Services.AddScoped<WatchHistoryRepository>();

// Services
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<ProfileService>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<SubscriptionPlanService>();
builder.Services.AddScoped<UserSubscriptionService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<ContentService>();
builder.Services.AddScoped<GenreService>();
builder.Services.AddScoped<ContentGenreService>();
builder.Services.AddScoped<WatchlistService>();
builder.Services.AddScoped<EpisodeService>();
builder.Services.AddScoped<WatchHistoryService>();

// Database connection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// JWT Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");

var key = Encoding.UTF8.GetBytes(
    builder.Configuration["Jwt:Key"]!
);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings["Issuer"],

            ValidateAudience = true,
            ValidAudience = jwtSettings["Audience"],

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),

            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "JWT token daxil edin."
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});


// Controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Authentication mütl?q Authorization-dan ?vv?l olmal?d?r
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
