using Auth.Application.Config;
using Auth.Infrastructure.Caching;
using Auth.Infrastructure.Config;
using Auth.Infrastructure.Persistence;
using Auth.Infrastructure.Persistence.Seed;
using Auth.Infrastructure.Security;
using Auth.WebAPI.Middlewares;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Observability;
using Serilog;
using StackExchange.Redis;
using System.Data;
var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddGrpc();
builder.AddObservability();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IDbConnection>(sp =>
{
    var connectionString =
        sp.GetRequiredService<IConfiguration>()
          .GetConnectionString("DefaultConnection");

    return new SqlConnection(connectionString);
});
builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection("Jwt"))
    .Validate(o => !string.IsNullOrWhiteSpace(o.SecretKey), "Jwt:SecretKey is required")
    .Validate(o => !string.IsNullOrWhiteSpace(o.Issuer), "Jwt:Issuer is required")
    .Validate(o => !string.IsNullOrWhiteSpace(o.Audience), "Jwt:Audience is required")
    .ValidateOnStart();
builder.Services.Configure<RedisOptions>(builder.Configuration.GetSection("Redis"));

builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var options = sp
        .GetRequiredService<IOptions<RedisOptions>>()
        .Value;

    var redisConfiguration = ConfigurationOptions.Parse(options.ConnectionString);
    redisConfiguration.Password = options.Password;
    return ConnectionMultiplexer.Connect(redisConfiguration);
});
//builder.Host.UseSerilog();
builder.Services.AddHttpContextAccessor();
builder.Services.AddApplicationConfig();
builder.Services.AddInfrastructureConfig(builder.Configuration).AddAuthenticationConfig();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Please enter token"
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
});

var app = builder.Build();
using var scope = app.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();

const int maxDatabaseRetryAttempts = 30;
for (var attempt = 1; attempt <= maxDatabaseRetryAttempts; attempt++)
{
    try
    {
        await AuthDataSeeder.SeedAsync(db);
        break;
    }
    catch (SqlException exception) when (
        attempt < maxDatabaseRetryAttempts &&
        (exception.Number == 53 ||
         exception.Number == -1 ||
         exception.Number == 2 ||
         exception.Number == 40))
    {
        app.Logger.LogWarning(
            exception,
            "SQL Server is not ready. Retrying database migration and seeding ({Attempt}/{MaxAttempts})",
            attempt,
            maxDatabaseRetryAttempts);
        await Task.Delay(TimeSpan.FromSeconds(5));
    }
}
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<ExceptionMiddleware>();
app.UseSerilogRequestLogging();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
