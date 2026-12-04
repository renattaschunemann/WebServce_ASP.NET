using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;
using EcoTrack.Esg.Api.Data;
using EcoTrack.Esg.Api.Exceptions;
using EcoTrack.Esg.Api.Mappings;
using EcoTrack.Esg.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuração do Banco de Dados (Suporta SQLite com Migrations, Oracle FIAP, SQL Server LocalDB e InMemory para testes)
var dbProvider = builder.Configuration["DatabaseProvider"] ?? "Oracle";

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (dbProvider.Equals("Oracle", StringComparison.OrdinalIgnoreCase))
    {
        var oracleConn = builder.Configuration.GetConnectionString("OracleConnection");
        if (string.IsNullOrWhiteSpace(oracleConn))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:OracleConnection must be configured when DatabaseProvider is Oracle.");
        }

        options.UseOracle(oracleConn, oracleOptions =>
            oracleOptions.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19));
    }
    else if (dbProvider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
    {
        var sqlConn = builder.Configuration.GetConnectionString("SqlServerConnection");
        options.UseSqlServer(sqlConn);
    }
    else if (dbProvider.Equals("InMemory", StringComparison.OrdinalIgnoreCase))
    {
        options.UseInMemoryDatabase("EcoTrackEsgDb");
    }
    else
    {
        var sqliteConn = builder.Configuration.GetConnectionString("SqliteConnection") ?? "Data Source=ecotrack_esg.db";
        options.UseSqlite(sqliteConn);
    }
});

// 2. AutoMapper (MVVM Mapping: Model <-> ViewModel)
builder.Services.AddAutoMapper(typeof(MappingProfile));

// 3. Injeção de Dependência dos Serviços de Negócio ESG
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITipoResiduoService, TipoResiduoService>();
builder.Services.AddScoped<IPontoColetaService, PontoColetaService>();
builder.Services.AddScoped<IDescarteService, DescarteService>();
builder.Services.AddScoped<IColetaService, ColetaService>();
builder.Services.AddScoped<INotificacaoService, NotificacaoService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

// 4. Tratamento Global de Exceções (RFC 7807 ProblemDetails)
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// 5. Controllers, Serialização JSON de Enums e Validação Avançada de ViewModels
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var problemDetails = new ValidationProblemDetails(context.ModelState)
            {
                Type = "https://ecotrack.fiap.com.br/errors/validation-error",
                Title = "Erro de Validação nos Dados de Entrada",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Um ou mais campos da ViewModel contêm valores inválidos.",
                Instance = context.HttpContext.Request.Path
            };
            problemDetails.Extensions["timestamp"] = DateTime.UtcNow;
            return new BadRequestObjectResult(problemDetails);
        };
    });

// 6. Autenticação JWT Bearer e Autorização RBAC (ADMIN, OPERADOR, CIDADAO)
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey))
{
    throw new InvalidOperationException("Jwt:Key must be configured.");
}

if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException("Jwt:Key must contain at least 32 UTF-8 bytes.");
}

var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "EcoTrack.Esg.Api";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "EcoTrack.Esg.Clients";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// 7. Documentação OpenAPI / Swagger com Suporte a JWT Bearer
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "EcoTrack ESG API - Gestão de Resíduos e Coleta Seletiva (.NET 8 MVVM)",
        Version = "v1",
        Description = "Web Service RESTful em ASP.NET Core 8 com arquitetura MVVM, EF Core Migrations, paginação otimizada, validações avançadas, tratamento global de exceções (ProblemDetails) e segurança JWT RBAC."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Insira o token JWT no formato: Bearer {seu_token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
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

// Execução automática de Migrations / Seed Data na inicialização
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbInitializer.Initialize(db);
}

app.UseExceptionHandler();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "EcoTrack ESG API v1");
    c.RoutePrefix = "swagger";
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
