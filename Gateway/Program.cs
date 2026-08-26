using Credit.Shared.Configurations;
using CREDIT.YarpGateway.Api.Middlewares;
using CREDIT.YarpGateway.Api.RateLimiter;
using CREDIT.YarpGateway.Api.Settings;
using System.Reflection;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpLogging(options =>
{
    // Optional: Configure HTTP logging options
    options.LoggingFields = Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.All;
    options.RequestBodyLogLimit = 4096; // Log up to 4 KB of request body
    options.ResponseBodyLogLimit = 4096; // Log up to 4 KB of response body
});

// Add YARP
builder.Services.AddReverseProxy()
	.LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));


builder.Services.Configure<RateLimitingSettings>(builder.Configuration.GetSection("RateLimitingSettings"));
builder.Services.AddSingleton<IRateLimitingRuleProvider, RateLimitingRuleProvider>();

// Add Rate Limiter
builder.Services.AddRateLimiter(options =>
{
	options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
	{
		var ruleProvider = context.RequestServices.GetRequiredService<IRateLimitingRuleProvider>();

		string partitionKey = ruleProvider.GetPartitionKey(context);
		var rule = ruleProvider.GetRule(context);

		return RateLimitPartition.GetFixedWindowLimiter(
			partitionKey,
			_ => new FixedWindowRateLimiterOptions
			{
				PermitLimit = rule.PermitLimit,
				Window = TimeSpan.FromSeconds(rule.WindowSeconds),
				QueueLimit = rule.QueueLimit,
				QueueProcessingOrder = QueueProcessingOrder.OldestFirst
			});
	});

	options.OnRejected = async (context, cancellationToken) =>
	{
		context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
		await context.HttpContext.Response.WriteAsync("Too many requests. Please try again later.", cancellationToken);
	};
});

var configurationBuilder = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.json", optional: true).Build();

LoggingConfig.ConfigureSerilogLoggingOnlyFile(
"DefaultEnvironment",
configurationBuilder,
Assembly.GetExecutingAssembly().GetName().Name);

var app = builder.Build();
//app.UseSerilogRequestLogging();
app.UseHttpLogging();

app.UseMiddleware<LoggingMiddleware>();
app.UseRouting();


app.UseCors(builder =>
{
    builder.WithOrigins(
        "http://localhost:4200",
        "http://localhost:4201",
        "http://localhost:4202",
        "http://localhost:4203",
        "https://personaltesting.credit.sa",
        "https://testing.credit.sa",
        "https://credit.sa",
        "https://gatewaytest.credit.sa",
        "https://staging.credit.sa",
        "https://gateway.credit.sa",
        "https://prod.credit.sa", 
        "https://creditggw.credit.sa")
           .AllowAnyHeader()
           .AllowAnyMethod()
           .AllowCredentials();
		   //.SetIsOriginAllowed(origin => true);
});

// Enable rate limiting
app.UseRateLimiter();

app.UseWebSockets();
app.MapReverseProxy(proxyPipeline =>
{
    // Custom middleware to inspect requests and proxy features
    proxyPipeline.Use(async (context, next) =>
    {
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();

        // Log request headers
        foreach (var header in context.Request.Headers)
        {
            Serilog.Log.Information("Request Header: {Key} = {Value}", header.Key, header.Value);
        }

        // Access the ReverseProxyFeature
        var proxyFeature = context.GetReverseProxyFeature();
        if (proxyFeature != null)
        {
            Serilog.Log.Information("Route Config: {RouteConfig}",
                System.Text.Json.JsonSerializer.Serialize(proxyFeature.Route?.Config));
            Serilog.Log.Information("Cluster ID: {ClusterId}", proxyFeature.Cluster?.Config.ClusterId);
        }

        // Call the next middleware in the pipeline
        await next();
    });

    // Include YARP's built-in middleware for essential proxy functionalities
    proxyPipeline.UseSessionAffinity();
    proxyPipeline.UseLoadBalancing();
});

app.Run();

