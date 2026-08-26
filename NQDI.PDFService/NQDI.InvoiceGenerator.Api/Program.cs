using Serilog;
using Serilog.Events;
using Serilog.Exceptions;
using NQDI.InvoiceGenerator;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
configureLogging(builder.Configuration);

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
    app.UseSwaggerUI();
//}
app.UseMiddleware<LoggingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

void configureLogging(ConfigurationManager config)
{
    //var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
    string environment = config["Environment"] ?? "";
    var configurationBuilder = new ConfigurationBuilder()
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .AddJsonFile($"appsettings.{environment}.json", optional: true).Build();

    ConfigureSerilogLogging(configurationBuilder);
}
static void ConfigureSerilogLogging(IConfigurationRoot configuration)
{
    Log.Logger = new LoggerConfiguration()
        .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
        .Enrich.FromLogContext()
        .Enrich.WithExceptionDetails()        
        .Enrich.FromLogContext()        
        .WriteTo.Console()
        .WriteTo.Debug()
        .WriteTo.File("logs/actions.txt", rollingInterval: RollingInterval.Day, outputTemplate:
        @"{Timestamp:HH:mm:ss}
                  {Message} {NewLine}
                  {Exception}{NewLine}", restrictedToMinimumLevel: LogEventLevel.Information)        
        .Destructure.ToMaximumDepth(5)
        .ReadFrom.Configuration(configuration)
        .CreateLogger();

    Log.Information("App start");

}