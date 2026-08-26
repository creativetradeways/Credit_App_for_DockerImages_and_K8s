using Credit.Admin.API.Middlewares;
using Credit.Shared.Configurations;
using CREDIT.Auth.Core;
using CREDIT.Auth.Infrastructure;
using CREDIT.Core;
using CREDIT.Infrastructure;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Notifications;
using CREDIT.Integration.Application.Integration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Microsoft.VisualBasic;
using Nest;
using NQDI.Admin.API.Swagger;
using NQDI.Admin.Application;
using Serilog;
using Serilog.Events;
using Serilog.Exceptions;
using System;
using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Log = Serilog.Log;
using QuestPDF.Infrastructure;


namespace NQDI.Admin.API
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        public IConfiguration Configuration { get; }
        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

            services.AddHttpClient();
            services.AddHttpContextAccessor();

            var config = new AppSettingsConfiguration();
            Configuration.Bind(config);

            services.AddNaqdiInfrastructureDependencyInjection(config);
            services.AddNaqdiContextDependencyInjection(config);
            services.AddAdminApplicationDependencyInjection(config);


            var authConfig = new AuthAppSettingsConfiguration();
            Configuration.Bind(authConfig);
            services.AddAuthContextDependencyInjection(authConfig);
            services.AddAuthInfrastructureDependencyInjection(authConfig);

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(AppDomain.CurrentDomain.GetAssemblies()));

            var configIntegration = new CREDIT.Integration.Core.AppSettingsConfiguration();
            Configuration.Bind(configIntegration);
            services.AddIntegrationDependencyInjection(configIntegration);


            //services.AddControllers();
            services.AddControllers(options =>
            {
                //add filter by instance
                //options.Filters.Add(new InputValidationActionFilter());
            });
            //disable default model validation, because we handle this in InputValidationActionFilter and LoggingMiddleware.
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });

            services.AddControllers().AddJsonOptions(x =>
                x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

            services.AddAuthentication(x =>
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
                        // If the request is for our hub...
                        var path = context.HttpContext.Request.Path;
                        if (!string.IsNullOrEmpty(accessToken) && (path.StartsWithSegments("/notify")))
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

            services.AddSignalR();
            //services.AddAutoMapper(typeof(Startup));
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            services.AddSwaggerGen(swagger =>
            {
                //This is to apply global headers for all requests
                swagger.OperationFilter<HeaderOperationFilter>();
                //This is to export enums to front
                swagger.SchemaFilter<EnumSchemaFilter>();
                //This is to generate the Default UI of Swagger Documentation  
                swagger.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "Credit.Admin.API",
                    Description = "Credit.Admin.API"
                });
                swagger.CustomOperationIds(
                        d => (d.ActionDescriptor as ControllerActionDescriptor)?.ControllerName + (d.ActionDescriptor as ControllerActionDescriptor)?.ActionName
                    );
                // To Enable authorization using Swagger (JWT)  
                swagger.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter 'Bearer' [space] and then your valid token in the text input below.\r\n\r\nExample: \"Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9\"",
                });
                swagger.AddSecurityRequirement(new OpenApiSecurityRequirement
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
                            new string[] {}
                    }
                });
            });

            services.AddSingleton<IElasticClient>(sp =>
            {
                var settings = new ConnectionSettings(new Uri(config.ElasticConfiguration.Url))
                    .DefaultIndex("your-default-index")
                    .PrettyJson()
                    .DisableDirectStreaming();

                return new ElasticClient(settings);
            });

            configureLogging(config);

        }
        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, AppSettingsConfiguration config)
        {
            app.UseCors(x => x
            .WithOrigins(
                "http://localhost:4200",
                "http://localhost:4201",
                "http://localhost:4202",
                "http://localhost:4203",
                "https://personaltesting.credit.sa",
                "https://testing.credit.sa",
                "https://staging.credit.sa",
                "https://prod.credit.sa",
                "https://gateway.credit.sa",
                "https://creditggw.credit.sa"
                )
            .AllowAnyMethod()
                .AllowAnyHeader()
                //.SetIsOriginAllowed(origin => true) // allow any origin
                .AllowCredentials()); // allow credentials
            app.Use((context, next) =>
            {
                context.Request.EnableBuffering();
                return next();
            });
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            if (config.EnvironmentSettings.EnableSwagger)
            {
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "ERP.Auth.API v1"));
            }
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            // global error handler
            app.UseMiddleware<LoggingMiddleware>();
            app.UseMiddleware<LogUserDataMiddleware>();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapHub<NotificationHub>("/notify");
                endpoints.MapControllers();
            });
            using (var scope = app.ApplicationServices.GetService<IServiceScopeFactory>().CreateScope())
            {
                //scope.ServiceProvider.GetRequiredService<NQDIDashboardContext>().Database.Migrate();
                //scope.ServiceProvider.GetRequiredService<NQDIDashboardLogContext>().Database.Migrate();
                scope.ServiceProvider.GetRequiredService<NaqdiContext>().Database.Migrate();
                //scope.ServiceProvider.GetRequiredService<NQDIDashboardLogContext>().Database.Migrate();
            }
        }
        void configureLogging(AppSettingsConfiguration config)
        {
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            var configurationBuilder = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{environment}.json", optional: true).Build();

            LoggingConfig.ConfigureSerilogLogging(
            config.Environment,
            configurationBuilder,
            config.ElasticConfiguration.Url,
            Assembly.GetExecutingAssembly().GetName().Name);
        }
    }
}
