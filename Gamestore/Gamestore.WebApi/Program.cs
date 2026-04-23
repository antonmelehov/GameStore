using System.Text;
using FluentValidation.AspNetCore;
using Gamestore.Application;
using Gamestore.Application.Abstractions.Auth;
using Gamestore.Application.Features.Orders;
using Gamestore.Application.Features.Payments;
using Gamestore.Infrastructure;
using Gamestore.Infrastructure.Options;
using Gamestore.Infrastructure.Persistence;
using Gamestore.WebApi.Infrastructure.Auth;
using Gamestore.WebApi.Infrastructure.BigData;
using Gamestore.WebApi.Infrastructure.Errors;
using Gamestore.WebApi.Infrastructure.Migrations;
using Gamestore.WebApi.Middleware;
using Gamestore.WebApi.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddApplication();
builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, HttpCurrentUser>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<AppExceptionHandler>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    var xml = Path.Combine(AppContext.BaseDirectory, "Gamestore.WebApi.xml");
    if (File.Exists(xml))
    {
        c.IncludeXmlComments(xml, includeControllerXmlComments: true);
    }

    c.DocInclusionPredicate((docName, apiDesc) => true);
});

// API Versioning
builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true;
    options.ApiVersionReader = ApiVersionReader.Combine(
        new QueryStringApiVersionReader("api-version"),
        new HeaderApiVersionReader("X-Version"));
});

// ResponseCaching
builder.Services.AddResponseCaching();

builder.Services.Configure<GameCountHeaderOptions>(o =>
{
    o.HeaderName = "x-total-number-of-games";
    o.Enabled = true;
    o.PathFilter = path => path.StartsWith("/api", StringComparison.OrdinalIgnoreCase);
});

builder.Services.Configure<GameStatisticsOptions>(o =>
{
    o.EnableCaching = true;
    o.CacheTtl = TimeSpan.FromMinutes(1);
});

builder.Services.Configure<OrdersOptions>(builder.Configuration.GetSection("Orders"));

builder.Services.Configure<PaymentOptions>(builder.Configuration.GetSection("Payment"));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwt = builder.Configuration.GetSection("Jwt");
        var issuer = jwt["Issuer"];
        var audience = jwt["Audience"];
        var signingKey = jwt["SigningKey"];

        if (string.IsNullOrWhiteSpace(issuer) ||
            string.IsNullOrWhiteSpace(audience) ||
            string.IsNullOrWhiteSpace(signingKey))
        {
            throw new InvalidOperationException("Jwt settings are not configured (Jwt:Issuer, Jwt:Audience, Jwt:SigningKey).");
        }

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,

            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),

            ClockSkew = TimeSpan.FromSeconds(30),
        };
    });

builder.Services.AddGamestoreAuthorization();

// CORS
builder.Services.AddCors(o =>
{
    o.AddPolicy("Default", p => p
        .AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader()
        .WithExposedHeaders("x-total-number-of-games"));
});

builder.Services.AddTransient<TotalGamesCountHeaderMiddleware>();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddHostedService<Gamestore.WebApi.Infrastructure.Mongo.CommentsIndexesHostedService>();

builder.Host.UseSerilog((ctx, services, cfg) =>
{
    var logRoot = Path.Combine(builder.Environment.ContentRootPath, "logs");
    cfg.MinimumLevel.Information()
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Application", "Gamestore")
        .WriteTo.Console()
        .WriteTo.File(
            Path.Combine(logRoot, "app-.txt"),
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 7,
            shared: true,
            outputTemplate: "{Timestamp:HH:mm:ss.fff} [{Level:u3}] {SourceContext} {Message:lj}{NewLine}{Exception}")
        .WriteTo.File(
            Path.Combine(logRoot, "errors-.txt"),
            restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Error,
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 14,
            shared: true);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    app.UseSwagger();
    app.UseSwaggerUI();
}

if (await MigrationRunner.TryRunAsync(app, args))
{
    return;
}

if (await BigDataSeedRunner.TryRunAsync(app, args))
{
    return;
}

app.UseHttpsRedirection();

var gamestoreUiAppDirectory = builder.Configuration.GetValue<string?>("GamestoreUiAppDirectory");

if (!string.IsNullOrWhiteSpace(gamestoreUiAppDirectory))
{
    var uiRoot = Path.Combine(builder.Environment.ContentRootPath, gamestoreUiAppDirectory);

    if (Directory.Exists(uiRoot))
    {
        app.UseDefaultFiles(new DefaultFilesOptions
        {
            FileProvider = new PhysicalFileProvider(uiRoot),
            RequestPath = string.Empty,
        });

        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(uiRoot),
            RequestPath = string.Empty,
        });
    }
}
else
{
    app.UseDefaultFiles();
    app.UseStaticFiles();
}

app.UseExceptionHandler();
app.UseSerilogRequestLogging(opts =>
{
    opts.MessageTemplate =
        "HTTP {RequestMethod} {RequestPath} from {ClientIp} responded {StatusCode} in {Elapsed:0.0000} ms";
    opts.EnrichDiagnosticContext = (diag, ctx) =>
    {
        var ip = ctx.Connection.RemoteIpAddress?.ToString();
        diag.Set("ClientIp", ip ?? "unknown");
    };
});
app.UseCors("Default");
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<TotalGamesCountHeaderMiddleware>();
app.UseResponseCaching();
app.MapControllers();
app.Run();