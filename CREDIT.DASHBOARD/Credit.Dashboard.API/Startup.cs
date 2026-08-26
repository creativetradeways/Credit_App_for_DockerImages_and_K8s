using Credit.Dashboard.API.Filters;
using Credit.Dashboard.API.Middlewares;
using Credit.Dashboard.API.Swagger;
using Credit.Dashboard.Application;
using Credit.Shared.Configurations;
using Credit.Shared.Filters;
using CREDIT.Application;
using CREDIT.Application.Contract.Commands.AddPersonLContract;
using CREDIT.Application.Contract.Services;
using CREDIT.Application.Contract.Services.Interface;
using CREDIT.Application.Reminders;
using CREDIT.Auth.Infrastructure;
using CREDIT.AutoLeasing.Application.Services.FinalApprovalRequests.Commands.AddALContract;
using CREDIT.Core;
using CREDIT.CreditCard.Application.Services.FinalApprovalRequests.Commands.AddCcContract;
using CREDIT.Infrastructure;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Notifications;
using CREDIT.Integration.Application.Integration;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Infrastructure.Data;
using CREDIT.PropertyLoan.Application.Services.FinalApprovalRequests.Commands.AddPLContract;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Nest;
using Serilog;
using Serilog.Events;
using Serilog.Exceptions;
using Serilog.Formatting.Elasticsearch;
using Serilog.Sinks.Elasticsearch;
using System;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Credit.Dashboard.API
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
            //services.AddSingleton(config);
            
            services.AddHttpClient();
            services.AddHttpContextAccessor();
			var config = new CREDIT.Core.AppSettingsConfiguration();
            Configuration.Bind(config);
            services.AddNaqdiInfrastructureDependencyInjection(config);
            services.AddNaqdiContextDependencyInjection(config);
			services.AddCreditDashboardApplicationDependencyInjection(config);
			services.AddLookupServices(config);
			//--
			var authConfig = new CREDIT.Auth.Core.AuthAppSettingsConfiguration();
			Configuration.Bind(authConfig);
			services.AddAuthInfrastructureDependencyInjection(authConfig);
			services.AddAuthContextDependencyInjection(authConfig);

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(AppDomain.CurrentDomain.GetAssemblies()));
			services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetAssembly(typeof(AddPersonLContractCommandHandler))));
			services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetAssembly(typeof(AddPLContractCommand))));
			services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetAssembly(typeof(AddALContractCommand))));
			services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetAssembly(typeof(AddCcContractCommand))));
           
            var configIntegration = new CREDIT.Integration.Core.AppSettingsConfiguration();
			Configuration.Bind(configIntegration);
			services.AddIntegrationDependencyInjection(configIntegration);

			services.AddScoped<GlobalInfo>();

			services.AddScoped<CustomAuthorizeFilter>();

            //services.AddControllers();
            services.AddControllers(options =>
            {
                //add filter by instance
                options.Filters.Add(new InputValidationActionFilter());
            });

            //disable default model validation, because we handle this in InputValidationActionFilter and LoggingMiddleware.
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });

            ////Adding Authentication
            //services.AddAuthentication(options =>
            //{
            //    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            //    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            //    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            //})
            //// Adding Jwt Bearer
            //.AddJwtBearer(options =>
            //{
            //    options.SaveToken = true;
            //    options.RequireHttpsMetadata = false;
            //    options.TokenValidationParameters = new TokenValidationParameters()
            //    {
            //        ValidateIssuer = true,
            //        ValidateAudience = true,
            //        ValidAudience = config.JWT.Audience,
            //        ValidIssuer = config.JWT.Issuer,
            //        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.JWT.SecretKey))
            //    };
            //    options.Events = new JwtBearerEvents
            //    {
            //        OnMessageReceived = context =>
            //        {
            //            var accessToken = context.Request.Query["access_token"];

            //            // If the request is for our hub...
            //            var path = context.HttpContext.Request.Path;
            //            if (!string.IsNullOrEmpty(accessToken) &&
            //                (path.StartsWithSegments("/notify")))
            //            {
            //                // Read the token out of the query string
            //                context.Token = accessToken;
            //            }
            //            return Task.CompletedTask;
            //        }
            //    };
            //});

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
            services.AddSignalR(x => {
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
                    Title = "CREDIT.Dashboard.API",
                    Description = "CREDIT.Dashboard.API"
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

            configureLogging(config);


            services.AddHangfire(opt =>
            {
                opt.SetDataCompatibilityLevel(CompatibilityLevel.Version_180);
                opt.UseSimpleAssemblyNameTypeSerializer();
                opt.UseRecommendedSerializerSettings();
                //configure the job storage
                opt.UseSqlServerStorage(Configuration.GetConnectionString("HangfireConnectionString"),
                    new SqlServerStorageOptions
                    {
                        PrepareSchemaIfNecessary = true,
                        EnableHeavyMigrations = true,
                        SlidingInvisibilityTimeout = TimeSpan.FromSeconds(config.FinalApprovalBackgroundServiceSetting.SlidingInvisibilityTimeout),
                        QueuePollInterval = config.FinalApprovalBackgroundServiceSetting.QueuePollInterval == 0 ?
                        TimeSpan.Zero : TimeSpan.FromSeconds(config.FinalApprovalBackgroundServiceSetting.QueuePollInterval),
                        SchemaName = "Personal"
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

            //JobStorage.Current = new SqlServerStorage(Configuration.GetConnectionString("HangfireConnectionString"));
            //RecurringJob.RemoveIfExists("PersonalSubmitFinalApprovalRequest");

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, AppSettingsConfiguration config)
        {
            IdentityModelEventSource.ShowPII = true;
            app.UseCors(x => x
                .WithOrigins(
                "http://localhost:4200",
                "http://localhost:4201",
                "http://localhost:4202",
                "http://localhost:4203",
                "http://localhost:4200",
                "https://testing.credit.sa", 
                "https://prod.credit.sa",
                "https://gateway.credit.sa",
                "https://creditggw.credit.sa")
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
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "CREDIT.Dashboard.API v1"));
            }
            

            app.UseHttpsRedirection();

            app.UseRouting();
            app.UseStaticFiles();

            app.UseHangfireDashboard();
            app.UseAuthentication();

            app.UseAuthorization();

            // global error handler
            app.UseMiddleware<LoggingMiddleware>();
            app.UseMiddleware<GlobalInfoMiddleware>();
            
            app.UseMiddleware<LogUserDataMiddleware>();
            app.UseSerilogRequestLogging();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapHub < NotificationHub>("/notify");
                endpoints.MapControllers();

            });

            app.UseHangfireDashboard("/hangfire", new DashboardOptions
            {
                Authorization = new[] { new HangfireAuthorizationFilter() }
            });

			var manager = new RecurringJobManager();
			if (!(config?.Testing?.Mode ?? false) && (config?.WeeklyLoanRequestsReminderSettings?.IsEnabled ?? false))
			{
				manager.AddOrUpdate<WeeklyPendingFundingReminderJob>("WeeklyPendingFundingReminder", x => x.Execute(CancellationToken.None), config.WeeklyLoanRequestsReminderSettings.CronExpression);
			}

			using (var scope = app.ApplicationServices.GetService<IServiceScopeFactory>().CreateScope())
			{
                scope.ServiceProvider.GetRequiredService<NaqdiContext>().Database.Migrate();
                scope.ServiceProvider.GetRequiredService<NaqdiLogContext>().Database.Migrate();
            }
			using (var scope = app.ApplicationServices.GetService<IServiceScopeFactory>().CreateScope())
			{
				scope.ServiceProvider.GetRequiredService<NAQDIIntegrationContext>().Database.Migrate();
				//scope.ServiceProvider.GetRequiredService<NAQDIIntegrationLogContext>().Database.Migrate();
			}
		}

        void configureLogging(AppSettingsConfiguration config)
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
