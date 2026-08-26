using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.OpenApi.Models;
using NAQDI.Auth.Application;
using NAQDI.Auth.Infrastructure;
using NAQDI.PropertyLoan.Application;
using NAQDI.PropertyLoan.Core;
using NAQDI.PropertyLoan.Infrastructure;

namespace NAQDI.PrsonalLoanBackgroundService.Api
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
            //config appsettings
            var config = new AppSettingsConfiguration();
            Configuration.Bind(config);
            //services.AddSingleton(config);


            //get auth config
            var authConfig = new Auth.Core.AppSettingsConfiguration();
            Configuration.Bind(authConfig);

            services.AddNaqdiInfrastructureDependencyInjection(config);
            services.AddNaqdiContextDependencyInjectionSinglton(config);
            services.AddNaqdiApplicationDependencyInjection(config);

            //register auth dependencies
            services.AddAuthInfrastructureDependencyInjection(authConfig);
            services.AddAuthApplicationDependencyInjection(authConfig);
            services.AddAuthContextDependencyInjectionSingleTon(authConfig);

            //services.AddTransient<IAlrajhiBackgroundTask, AlrajhiBackgroundTask>();
            services.AddControllers();

            //disable default model validation, because we handle this in InputValidationActionFilter and LoggingMiddleware.
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });


            services.AddAutoMapper(typeof(Startup));
            services.AddSignalR();
            services.AddSwaggerGen(swagger =>
            {
                //This is to apply global headers for all requests
                //swagger.OperationFilter<HeaderOperationFilter>();

                //This is to export enums to front
                //swagger.SchemaFilter<EnumSchemaFilter>();

                //This is to generate the Default UI of Swagger Documentation  
                swagger.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "NAQDI.PrsonalLoanBackgroundService.Api",
                    Description = "NAQDI.PrsonalLoanBackgroundService.Api"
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
                 

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, AppSettingsConfiguration config)
        {

            app.UseCors(x => x
                .AllowAnyMethod()
                .AllowAnyHeader()
                .SetIsOriginAllowed(origin => true) // allow any origin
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
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "NAQDI.PropertyLoan.API v1"));
            }


            app.UseHttpsRedirection();

            app.UseRouting();
            app.UseStaticFiles();


            app.UseAuthentication();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

        }
    }
}
