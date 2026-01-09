using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Pagamento.Api.Filters;
using Pagamento.Application;
using Pagamento.Application.Commands;
using Pagamento.Infrastructure;
using System.Globalization;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// Configurar ambiente da aplicação
ConfigureApplicationEnvironment();

// Add services to the container
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

// Configurar autenticação
ConfigureAuthentication(builder);

// Configurar autorização
ConfigureAuthorization(builder);

// Add health checks
builder.Services.AddHealthChecks();

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ApiExceptionFilterAttribute>();
});

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(ProcessCheckoutCommand).Assembly)
);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "FastFood Payment API",
        Version = "v1",
        Description = "API para gerenciamento de pagamentos do FastFood"
    });
});


var app = builder.Build();

var connection = app.Configuration.GetConnectionString("PagamentoDbConnection");

if (!string.IsNullOrWhiteSpace(connection))
{
    ExecuteMigrations(app);
}


// Configure the HTTP request pipeline
ConfigurePipeline(app);

// Aplicar migrations automaticamente em desenvolvimento
ExecuteMigrations(app);

await app.RunAsync();

// Métodos auxiliares para reduzir complexidade cognitiva
static void ConfigureApplicationEnvironment()
{
    // Configurar o fuso horário padrão para o Brasil
    TimeZoneInfo brazilTimeZone;
    try
    {
        brazilTimeZone = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
    }
    catch
    {
        brazilTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
    }
    AppDomain.CurrentDomain.SetData("TimeZone", brazilTimeZone);

    // Configurar a cultura padrão para pt-BR
    var cultureInfo = new CultureInfo("pt-BR");
    CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
    CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;
}

static void ConfigureAuthentication(WebApplicationBuilder builder)
{
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            var authority = builder.Configuration["Auth:Authority"];
            var audience = builder.Configuration["Auth:Audience"];
            if (string.IsNullOrWhiteSpace(authority) || string.IsNullOrWhiteSpace(audience))
            {
                ConfigureLocalJwt(options, builder.Configuration);
            }
            else
            {
                ConfigureExternalJwt(options, authority, audience, builder.Environment);
            }
        });
}

static void ConfigureLocalJwt(JwtBearerOptions options, IConfiguration configuration)
{
    // Em DEV, usar JWT local se Authority não estiver configurado
    var jwtSecret = configuration["Jwt:Secret"] ?? throw new InvalidOperationException("JWT Secret não configurado");
    var jwtIssuer = configuration["Jwt:Issuer"] ?? "fastfood-payment-api";
    var jwtAudience = configuration["Jwt:Audience"] ?? "fastfood-clients";

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)), // NOSONAR S6781
        ClockSkew = TimeSpan.FromMinutes(5)
    };
}

static void ConfigureExternalJwt(JwtBearerOptions options, string authority, string audience, IWebHostEnvironment environment)
{
    options.Authority = authority;
    options.Audience = audience;

    if (environment.IsDevelopment())
    {
        options.RequireHttpsMetadata = false;
    }

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ClockSkew = TimeSpan.FromMinutes(5),
        ValidIssuers = new[] { authority },
        ValidAudiences = new[] { audience }
    };
}

static void ConfigureAuthorization(WebApplicationBuilder builder)
{
    builder.Services.AddAuthorizationBuilder() // NOSONAR S4834
        .AddPolicy("AdminOnly", policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.RequireAssertion(context =>
            {
                var roles = context.User.FindAll("cognito:groups")
                    .Concat(context.User.FindAll("roles"))
                    .Concat(context.User.FindAll("role"))
                    .Select(c => c.Value);

                return roles.Any(role => role.Equals("admin", StringComparison.OrdinalIgnoreCase) ||
                                       role.Equals("administrator", StringComparison.OrdinalIgnoreCase));
            });
        });
}

static void ConfigurePipeline(WebApplication app)
{
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "FastFood Payment API v1");
            c.RoutePrefix = string.Empty; // Swagger UI na raiz
        });
    }

    app.UseHttpsRedirection();
    app.UseAuthentication();
    app.UseAuthorization();

    app.Use(async (context, next) =>
    {
        if (string.IsNullOrEmpty(context.Request.Path) || context.Request.Path == "/")
        {
            context.Response.Redirect("/swagger/index.html");
            return;
        }
        await next();
    });

    // Map health check endpoint
    app.MapHealthChecks("/health");
    app.MapControllers();
}

static void ExecuteMigrations(WebApplication app)
{
    if (app.Environment.IsDevelopment())
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;
        try
        {
            var context = services.GetRequiredService<Pagamento.Infrastructure.Data.PagamentoDbContext>();
            context.Database.Migrate();
        }
        catch (Exception ex)
        {
            var logger = services.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "Erro ao aplicar migrations");
        }
    }
}

return 0;

public partial class Program
{
    protected Program() { } 
}
