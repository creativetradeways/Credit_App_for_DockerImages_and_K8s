//using Credit.Dashboard.Reports.Server.Middlewares;
using System.Globalization;
using System.Text;
using Credit.Admin.Reports.Data;
using Credit.Admin.Reports.Server.Middlewares;
using Credit.Admin.Reports.Services;
using CREDIT.Auth.Core;
using CREDIT.Auth.Infrastructure;
using CREDIT.Core;
using CREDIT.Core.Global;
using CREDIT.Infrastructure;
using CREDIT.Infrastructure.Data;
using CREDIT.Integration.Application.Integration;
using DevExpress.AspNetCore;
using DevExpress.AspNetCore.Reporting;
//using Credit.Dashboard.Reports.Services;
//using Credit.Dashboard.Reports.Data;
using DevExpress.AspNetCore.Reporting.Logging;
using DevExpress.Security.Resources;
using DevExpress.XtraReports.Services;
using DevExpress.XtraReports.Web.ClientControls;
using DevExpress.XtraReports.Web.Extensions;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using NQDI.Admin.Application;
using Serilog;
using Serilog.Events;
using Serilog.Exceptions;
using System.Globalization;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using Nest;
using CREDIT.Integration.Infrastructure.Service;
using System.Reflection;

Environment.SetEnvironmentVariable("DOTNET_SYSTEM_GLOBALIZATION_INVARIANT", "false");
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);
var elasticConfig = builder.Configuration.GetSection("ElasticConfiguration").Get<CREDIT.Core.ElasticConfiguration>();

var config = new CREDIT.Core.AppSettingsConfiguration();
builder.Configuration.Bind(config);

builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();

builder.Services.AddNaqdiInfrastructureDependencyInjection(config);
builder.Services.AddNaqdiContextDependencyInjection(config);

builder.Services.AddAdminApplicationDependencyInjection(config);

var authConfig = new AuthAppSettingsConfiguration();
builder.Configuration.Bind(authConfig);
builder.Services.AddAuthContextDependencyInjection(authConfig);
builder.Services.AddAuthInfrastructureDependencyInjection(authConfig);

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(AppDomain.CurrentDomain.GetAssemblies()));
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetAssembly(typeof(IntegrationLogEventHandler))));

var configIntegration = new CREDIT.Integration.Core.AppSettingsConfiguration();
builder.Configuration.Bind(configIntegration);
builder.Services.AddIntegrationDependencyInjection(configIntegration);

//LoggerService.Initialize(new CustomReportingLoggerService(loggerFactory.CreateLogger("DXReporting")));

builder.Services.AddLogging();
AppDomain.CurrentDomain.SetData("DataDirectory", builder.Environment.ContentRootPath);
builder.Services.AddDevExpressControls();
//builder.Services.AddScoped<ReportStorageWebExtension, CustomReportStorageWebExtension>();
builder.Services.AddScoped<IReportProvider, CustomReportProvider>();
builder.Services.AddMvc();

builder.Services.ConfigureReportingServices(configurator => {
    if (builder.Environment.IsDevelopment())
        configurator.UseDevelopmentMode();

    configurator.ConfigureReportDesigner(designerConfigurator => {
    });
    configurator.ConfigureWebDocumentViewer(viewerConfigurator => {
        viewerConfigurator.UseCachedReportSourceBuilder();
        viewerConfigurator.RegisterConnectionProviderFactory<CustomSqlDataConnectionProviderFactory>();
    });
});

//builder.Services.AddScoped<IWebDocumentViewerAuthorizationService, DocumentViewerAuthorizationService>();
//builder.Services.AddScoped<IExportingAuthorizationService, DocumentViewerAuthorizationService>();
//builder.Services.AddScoped<WebDocumentViewerOperationLogger, DocumentViewerAuthorizationService>();
builder.Services.AddScoped<GlobalInfo>();

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-XSRF-TOKEN";
});

builder.Services.AddSingleton<IElasticClient>(sp =>
{
    var settings = new ConnectionSettings(new Uri(config.ElasticConfiguration.Url))
        .DefaultIndex("your-default-index")
        .PrettyJson()
        .DisableDirectStreaming();

    return new ElasticClient(settings);
});

configureLogging(config);

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    var encryptionKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.Jwt.EncryptionKey));
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.Jwt.SecretKey)),
        TokenDecryptionKey = encryptionKey,
        ValidateIssuer = false,
        ValidateAudience = false,
        ClockSkew = TimeSpan.Zero
    };
    x.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];

            if (!string.IsNullOrEmpty(accessToken))
            {
                // Read the token out of the query string
                context.Token = accessToken;
            }

            if (string.IsNullOrEmpty(context.Token))
            {
                context.Token = context.Request.Cookies["jwt"];
            }

            return Task.CompletedTask;
        }
    };
});

builder.Services.AddDbContext<ReportDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("ReportsDataConnectionString")));
//builder.Services.AddDbContext<NaqdiLogContext>(optionsAction: (DbContextOptionsBuilder m) => m.UseSqlServer("NAQDILogDB"));
builder.Services.AddDbContext<NaqdiContext>(m => m.UseSqlServer("NAQDIDB"));
builder.Services.Configure<LoggerOptions>(logOptions => {
    logOptions.LogMachineName = true;
    logOptions.Prefix = "START: ";
    logOptions.LogTimeStamp = true;
    logOptions.Suffix = " :END";
});

builder.Services.ConfigureReportingServices(configurator => {
    configurator.UseDevelopmentMode();
    // You can disable version validation manually:
    // configurator.UseDevelopmentMode(x => x.CheckClientLibraryVersions = false);
    // ...
});

builder.Logging.AddConsole();

builder.Services.AddCors(options => {
    options.AddPolicy("AllowCorsPolicy", builder => {
        // Allow all ports on local host.
        builder.WithOrigins(
            "http://localhost:29040",
            "http://localhost:4200",
            "http://localhost:4201",
            "http://localhost:4202",
            "http://localhost:4203",
            "http://dashboardclienttesting.credit.com", 
            "http://localhost:4200",
            "https://testing.credit.sa",
            "https://staging.credit.sa",
            "https://prod.credit.sa",
            "https://gateway.credit.sa",
            "https://creditggw.credit.sa"
            );
        //builder.AllowAnyOrigin();
        builder.SetIsOriginAllowed(origin => new Uri(origin).Host == "localhost");
        builder.AllowAnyHeader();
        builder.AllowAnyMethod();
        builder.AllowCredentials();
    });
});

builder.Services.AddSignalR(x => {
    x.EnableDetailedErrors = true;
});

var app = builder.Build();

var contentDirectoryAllowRule = DirectoryAccessRule.Allow(new DirectoryInfo(Path.Combine(app.Environment.ContentRootPath, "Content")).FullName);
AccessSettings.ReportingSpecificResources.TrySetRules(contentDirectoryAllowRule, UrlAccessRule.Allow());
DevExpress.XtraReports.Configuration.Settings.Default.UserDesignerOptions.DataBindingMode = DevExpress.XtraReports.UI.DataBindingMode.Expressions;


//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Error");
//    app.UseHsts();
//}
var loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();
//LoggerService.Initialize(new ReportingLoggerService(loggerFactory.CreateLogger("DXReporting")));
app.UseDevExpressControls();

//app.UseExceptionHandler("/error");
//app.UseDeveloperExceptionPage(); // Enable for development

using (var scope = app.Services.CreateScope()) {
    var services = scope.ServiceProvider;    
    services.GetService<ReportDbContext>().InitializeDatabase();
}

app.UseCors(x => x
    .WithOrigins(
    "http://localhost:4200",
    "https://testing.credit.sa",
    "https://staging.credit.sa",
    "https://prod.credit.sa")
    .AllowAnyMethod()
    .AllowAnyHeader()
    .AllowCredentials()
    //.SetIsOriginAllowed(origin => true)
    ); // allow credentials

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseDevExpressControls();
app.UseCors("AllowCorsPolicy");

System.Net.ServicePointManager.SecurityProtocol |= System.Net.SecurityProtocolType.Tls12;
//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller}/{action=Index}/{id?}");
app.UseAuthentication();
app.UseAuthorization();

app.MapFallbackToFile("/index.html");
app.UseMiddleware<LoggingMiddleware>();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action=Index}/{id?}");
    //endpoints.MapDevExpressControls(); // ensure this is mapped
});


//app.UseEndpoints(endpoints => {

//    endpoints.MapControllerRoute(

//        name: "default",

//        pattern: "{controller}/{action=Index}/{id?}");

//});


//app.Use(async (context, next) =>
//{
//    var tokens = context.RequestServices.GetRequiredService<IAntiforgery>().GetAndStoreTokens(context);
//    context.Response.Cookies.Append("XSRF-TOKEN", tokens.RequestToken!,
//        new CookieOptions { HttpOnly = false, Secure = true, SameSite = SameSiteMode.Strict });
//    await next();
//});



app.Run();

void configureLogging(AppSettingsConfiguration config)
{
    //var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
    var configurationBuilder = new ConfigurationBuilder()
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .AddJsonFile($"appsettings.{config.Environment}.json", optional: true).Build();

    ConfigureSerilogLogging(config.Environment, configurationBuilder);
}
static void ConfigureSerilogLogging(string environment, IConfigurationRoot configuration)
{
    Log.Logger = new LoggerConfiguration()
        .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
        .Enrich.FromLogContext()
        .Enrich.WithExceptionDetails()
        .Enrich.WithEnvironmentName()
        .Enrich.WithMachineName()
        .Enrich.WithClientIp()
        .Enrich.WithCorrelationId()
        .Enrich.FromLogContext()
        .Enrich.WithRequestHeader("User-Agent")
        .WriteTo.Console()
        .WriteTo.Debug()
        .WriteTo.File("logs/actions.txt", rollingInterval: RollingInterval.Day, outputTemplate:
        @"{Timestamp:HH:mm:ss} CLient IP: {ClientIp} Correlation Id: {CorrelationId}
                  UserName: {UserName} UserId: {UserId} SessionId: {SessionId} User Agent: {UserAgent}
                  {Message} {NewLine}
                  {Exception}{NewLine}", restrictedToMinimumLevel: LogEventLevel.Information)
        
        .ReadFrom.Configuration(configuration)
    .CreateLogger();

    Log.Information("App start");

}