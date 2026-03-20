using Bigbot.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Bigbot.Core.DBModels;
using Hangfire.Dashboard;
using Microsoft.OpenApi.Models;
using Bigbot.Core.Interface;
using Bigbot.Core.Repositories;
using Bigbot.Infrastructure.Authorization;
using Bigbot.Infrastructure.Services;
using Bigbot.Infrastructure.HttpClients;



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

//builder.Services.AddHttpClient();

builder.Services.AddHttpClient<FreelancerApiClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Freelancer:ApiBaseUrl"]!);
    // Example: https://www.freelancer.com/api
});

builder.Services.AddHttpClient<OpenAiClient>(client =>
{
    client.BaseAddress = new Uri("https://api.openai.com/v1/");
    client.Timeout = TimeSpan.FromSeconds(60);
});

builder.Services.AddHttpClient<GeminiClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Gemini:BaseUrl"]!);
    client.Timeout = TimeSpan.FromSeconds(60);
});




// Swagger
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Bigbot API",
        Version = "v1",
        Description = "Automated Freelancer Bidding Platform API"
    });

    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "JWT Authorization header using the Bearer scheme. Example: 'Bearer {token}'",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    };

    c.AddSecurityDefinition("Bearer", securityScheme);

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { securityScheme, Array.Empty<string>() }
    });
});


// Database
builder.Services.AddDbContext<BigbotContext>(options =>
{
    var cs = builder.Configuration.GetConnectionString("DefaultMySqlConnection");
    options.UseMySql(cs, ServerVersion.AutoDetect(cs));
});


// JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"]
    ?? throw new InvalidOperationException("JwtSettings:SecretKey is not configured.");


builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
        };
    });


// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
        policy.WithOrigins("http://localhost:4200",
                            "http://localhost:60756")

              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials());
});

//builder.Services.AddHangfire(configuration => configuration
//    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
//    .UseSimpleAssemblyNameTypeSerializer()
//    .UseRecommendedSerializerSettings()
//    .UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultSQLConnection")));

//builder.Services.AddHangfireServer();

// Application services

builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<ILoginRepo, LoginRepo>();
builder.Services.AddSingleton<JWTAuthManager>();
builder.Services.AddScoped<IFreelancerTokenRepository, FreelancerTokenRepository>();
builder.Services.AddScoped<IFreelancerProjectRepository, FreelancerProjectRepository>();
builder.Services.AddScoped<IFreelancerBidService, FreelancerBidService>();
builder.Services.AddScoped<IFreelancerAuthService, FreelancerAuthService>();
//builder.Services.AddScoped<FreelancerApiClient>();
//builder.Services.AddScoped<OpenAiClient>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserSettingRepository, UserSettingRepository>();
builder.Services.AddScoped<IFreelancerProjectService, FreelancerProjectService>();
builder.Services.AddScoped<IFreelancerProjectRepository, FreelancerProjectRepository>();
builder.Services.AddScoped<IBidService, BidService>();
builder.Services.AddScoped<IBidRepository, BidRepository>();
builder.Services.AddScoped<IBidDraftRepository, BidDraftRepository>();
builder.Services.AddScoped<IFreelancerProjectSyncService, FreelancerProjectSyncService>();
builder.Services.AddScoped<ISkillRepository, SkillRepository>();
builder.Services.AddScoped<ISkillService, SkillService>();






// AutoMapper
builder.Services.AddAutoMapper(typeof(Program));


var app = builder.Build();

// Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAngular");

app.UseAuthentication();

app.UseAuthorization();

// Hangfire dashboard
//app.UseHangfireDashboard("/hangfire", new DashboardOptions
//{
//    Authorization = new[] { new HangfireAuthorizationFilter() }
//});

app.MapControllers();

//// DB migration on startup
//using (var scope = app.Services.CreateScope())
//{
//    var dbContext = scope.ServiceProvider.GetRequiredService<BigbotContext>();
//    await dbContext.Database.MigrateAsync();
//}

app.Run();

// Hangfire Dashboard Authorization
public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context) => true; // TODO: secure this in production
}
