using System;
using System.Globalization;
using System.Text;
using System.Threading.Tasks; 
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
 
using NAQDI.Auth.Application;
using NAQDI.Auth.Core;
using NAQDI.Auth.Core.Global;
using NAQDI.Auth.Infrastructure;
using NAQDI.Auth.Infrastructure.Data;
using NAQDI.Auth.Infrastructure.Notification;


namespace NAQDI.Auth.SmsService.Api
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

            //call Dependency Injection Methods from other layers
            services.AddAuthInfrastructureDependencyInjection(config);
            services.AddAuthContextDependencyInjection(config);


            services.AddAuthApplicationDependencyInjection(config);

            //services.AddControllers();

            services.AddMvc()
        .ConfigureApiBehaviorOptions(options => {
            options.SuppressModelStateInvalidFilter = true;
        }).SetCompatibilityVersion(CompatibilityVersion.Version_2_2);


            services.AddControllers( );

            //disable default model validation, because we handle this in InputValidationActionFilter and LoggingMiddleware.
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
                options.InvalidModelStateResponseFactory = actionContext => new BadRequestObjectResult(actionContext.ModelState);
            });

             
            services.AddSignalR();

            services.AddAutoMapper(typeof(Startup));

            services.AddSwaggerGen(swagger =>
            { 
                swagger.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "NAQDI.Auth.API",
                    Description = "NAQDI.Auth.API"
                }); 
            });
            services.Configure<IdentityOptions>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;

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
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "NAQDI.Auth.Auth.API v1"));
            }
          

            app.UseHttpsRedirection();

            app.UseRouting();
            app.UseStaticFiles();


            app.UseAuthentication();

            app.UseAuthorization();

            

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapHub<NotificationHub>("/notify");
                endpoints.MapControllers();
            });

            using (var scope = app.ApplicationServices.GetService<IServiceScopeFactory>().CreateScope())
            {
                //scope.ServiceProvider.GetRequiredService<NAQDIAuthContext>().Database.Migrate();
                //scope.ServiceProvider.GetRequiredService<NAQDIAuthLogContext>().Database.Migrate();
            }

            //for lang
            app.Use(async (context, next) =>
            {
                var culture = new CultureInfo("ar");
                var cultureQuery = context.Request.Headers["lang"];
                if (!string.IsNullOrWhiteSpace(cultureQuery))
                    culture = new CultureInfo(cultureQuery);
                CultureInfo.CurrentCulture = culture;
                CultureInfo.CurrentUICulture = culture;
                GlobalInfo.lang = CultureInfo.CurrentCulture.TwoLetterISOLanguageName;
                await next(context);
            });
        }
    }
}
