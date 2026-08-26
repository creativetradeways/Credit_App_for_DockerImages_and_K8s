using CREDIT.Auth.Application.Admin;
using Hangfire;
using Hangfire.SqlServer;
using MediatR;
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
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using CREDIT.Auth.API.Filters;
using CREDIT.Auth.API.Middlewares;
using CREDIT.Auth.API.Swagger;
using CREDIT.Auth.Application;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Infrastructure;
using CREDIT.Auth.Infrastructure.Data;
using CREDIT.Integration.Application.Integration;
using Serilog;
using Serilog.Events;
using Serilog.Exceptions;
using Serilog.Formatting.Elasticsearch;
using Serilog.Sinks.Elasticsearch;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Dashboard.Auth.Application;
using Nest;
using CREDIT.Integration.Infrastructure.Service;
using Credit.Shared.Configurations;
using CREDIT.Auth.Application.Services.Nafath.Queries.GetNafathPendingStatus;
using CREDIT.Auth.Infrastructure.Notification.Hubs;
//using static Org.BouncyCastle.Math.EC.ECCurve;

namespace CREDIT.Auth.API
{

    //test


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
            //services.AddSingleton(config);
            services.AddHttpContextAccessor();

            services.AddHttpClient(); 

            //--
            var config = new AuthAppSettingsConfiguration();
            Configuration.Bind(config);
            services.AddAuthInfrastructureDependencyInjection(config);
            services.AddAuthContextDependencyInjection(config);
            services.AddAuthApplicationDependencyInjection(config);
            services.AddDashboardAuthApplicationDependencyInjection(config);
            services.AddAuthAdminDependencyInjection(config);

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(AppDomain.CurrentDomain.GetAssemblies()));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetAssembly(typeof(IntegrationLogEventHandler))));
            
            //--
            var configIntegration = new  Integration.Core.AppSettingsConfiguration();
            Configuration.Bind(configIntegration);
            services.AddIntegrationDependencyInjection(configIntegration);

            //services.AddControllers();

            services.AddMvc()
               .ConfigureApiBehaviorOptions(options =>
               {
                   options.SuppressModelStateInvalidFilter = true;
               }).SetCompatibilityVersion(CompatibilityVersion.Version_2_2);


            services.AddControllers(options =>
            {
                //add filter by instance
                //options.Filters.Add(new InputValidationActionFilter());
                //add filter By the type 
                options.Filters.Add(typeof(InputValidationActionFilter));
            });

            //disable default model validation, because we handle this in InputValidationActionFilter and LoggingMiddleware.
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
                options.InvalidModelStateResponseFactory = actionContext => new BadRequestObjectResult(actionContext.ModelState);
            });


            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                var encryptionKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.JWT.EncryptionKey));
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.JWT.SecretKey)),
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

            services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.None;
                options.Cookie.SameSite = SameSiteMode.None; 
            });

            services.AddSignalR(x=> {
                x.EnableDetailedErrors = true;
            });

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
                    Title = "CREDIT.Auth.API",
                    Description = "CREDIT.Auth.API"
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
            services.Configure<IdentityOptions>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.User.RequireUniqueEmail = true;
                //options.SignIn.RequireConfirmedPhoneNumber = true;
                //options.SignIn.RequireConfirmedEmail = true;

            });

            configureLogging(config);
            
            //hangfire client configuration
            services.AddHangfire(opt =>
            {
                opt.SetDataCompatibilityLevel(CompatibilityLevel.Version_180);
                opt.UseSimpleAssemblyNameTypeSerializer();
                opt.UseRecommendedSerializerSettings();
                //configure the job storage
                opt.UseSqlServerStorage(Configuration.GetConnectionString("HangfireConnectionString"),
                    new SqlServerStorageOptions {
                        PrepareSchemaIfNecessary = true,
                        EnableHeavyMigrations = true,
                        SlidingInvisibilityTimeout = TimeSpan.FromSeconds(config.NafathBgJobSettings.SlidingInvisibilityTimeout),
                        QueuePollInterval = config.NafathBgJobSettings.QueuePollInterval == 0? TimeSpan.Zero : TimeSpan.FromSeconds(config.NafathBgJobSettings.QueuePollInterval),
                        SchemaName = "Auth"
                    }).UseFilter(new HangFireLogFailureAttribute());
            });
            //hangfire server configuration we created the client and server in the same machine
            services.AddHangfireServer();

            services.AddSingleton<IElasticClient>(sp =>
            {
                var settings = new ConnectionSettings(new Uri(config.ElasticConfiguration.Url))
                    .DefaultIndex("your-default-index")
                    .PrettyJson()
                    .DisableDirectStreaming();

                return new ElasticClient(settings);
            });

            //confirge job every 40s
            //JobStorage.Current = new SqlServerStorage(Configuration.GetConnectionString("HangfireConnectionString"));
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, AuthAppSettingsConfiguration config)
        {
            IdentityModelEventSource.ShowPII = true;

            app.UseCors(x => x
                .WithOrigins(
                "http://localhost:4200",
                "http://localhost:4201",
                "http://localhost:4202",
                "http://localhost:4203",
                "https://testing.credit.sa",
                "https://personaltesting.credit.sa",
                "https://gatewaytest.credit.sa",
                "https://staging.credit.sa",
                "https://gatewaystaging.credit.sa",
                "https://prod.credit.sa",
                "https://gateway.credit.sa",
                "https://creditggw.credit.sa"
                )
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials()
                //.SetIsOriginAllowed(origin => true)
                ); // allow credentials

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
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "CREDIT.Auth.Auth.API v1"));
            }
            app.UseMiddleware<LanguageMiddleWare>();

            app.UseHttpsRedirection();



            if (!env.IsDevelopment())
            {
                app.UseHsts();
            }
            app.Use(async (context, next) =>
            {
                context.Response.Headers["X-Content-Type-Options"] = "nosniff";
                context.Response.Headers["X-Frame-Options"] = "DENY";
                context.Response.Headers["Content-Security-Policy"] = "default-src 'self'; frame-ancestors 'none';";

                if (!env.IsDevelopment())
                {
                    context.Response.Headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains";
                }

                await next();
            });


            app.UseRouting();
            app.UseStaticFiles();
            app.UseHangfireDashboard();

            app.UseAuthentication();
            app.UseAuthorization();

            // global error handler

            app.UseMiddleware<LoggingMiddleware>();
            
            app.UseMiddleware<LogUserDataMiddleware>();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapHub<RegistrationHub>("/api/registrationHub");
                endpoints.MapHub<NotificationHub>("/api/notifyHub");
                //endpoints.MapHub<SignalrDemoHub>("/notify");
                endpoints.MapControllers();
            });

            app.UseHangfireDashboard("/hangfire", new DashboardOptions
            {
                Authorization = new[] { new HangfireAuthorizationFilter() }
            });

            var manager = new RecurringJobManager();
            
             manager.AddOrUpdate<IMediator>("GetPendingStatus", x => x.Send( new NotifyUsersWithNafathSucessStatusQuery(),new CancellationToken()), "*/" + config.NafathBgJobSettings.RunEvery + " * * * * *");
            manager.AddOrUpdate<IIntegrationLogJob>("IntegrationLogJob", x => x.ExecuteAsync(), config.ElasticConfiguration.CronExpression);

            //manager.AddOrUpdate<ISMSProvider>("SendPendingSms", x => x.SendPendingSms(new CancellationToken()), "*/" + config.SmsRepositoryConstants.RunEvery + " * * * * *");
            //manager.AddOrUpdate<IEmailNotificationService>("SendPendingEmail", x => x.SendPendingEmail(new CancellationToken()), "*/" + config.MailSettings.RunEvery + " * * * * *");


            using (var scope = app.ApplicationServices.GetService<IServiceScopeFactory>().CreateScope())
            {
                scope.ServiceProvider.GetRequiredService<NAQDIAuthContext>().Database.Migrate();
                scope.ServiceProvider.GetRequiredService<NAQDIAuthLogContext>().Database.Migrate();
            }

            //for lang
            app.Use(async (context, next) =>
            {
                var culture = new CultureInfo("ar-SA");                
                culture.DateTimeFormat.Calendar = new GregorianCalendar();

                var cultureQuery = context.Request.Headers["lang"];
                if (!string.IsNullOrWhiteSpace(cultureQuery))
                {
                    culture = new CultureInfo(cultureQuery);                    
                    culture.DateTimeFormat.Calendar = new GregorianCalendar();
                }

                CultureInfo.CurrentCulture = culture;
                CultureInfo.CurrentUICulture = culture;
                CultureInfo.DefaultThreadCurrentCulture = culture;
                CultureInfo.DefaultThreadCurrentUICulture = culture;

                GlobalInfo.lang = CultureInfo.CurrentCulture.TwoLetterISOLanguageName;
                await next(context);
            });

            //app.UseSerilogRequestLogging();

        }

        void configureLogging(AuthAppSettingsConfiguration config)
        {
            //var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            var configurationBuilder = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{config.Environment}.json", optional: true).Build();

            LoggingConfig.ConfigureSerilogLogging(
            config.Environment,
            configurationBuilder,
            config.ElasticConfiguration.Url,
            Assembly.GetExecutingAssembly().GetName().Name);
        }
    }
}
