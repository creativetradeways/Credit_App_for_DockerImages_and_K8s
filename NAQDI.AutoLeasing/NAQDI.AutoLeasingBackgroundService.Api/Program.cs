using NAQDI.AutoLeasingBackgroundService.Api.Providers;

namespace NAQDI.AutoLeasingBackgroundService.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                }).ConfigureServices(s =>{

                    s.AddHostedService<AlahliBackgroundService>(); 
                    s.AddHostedService<AlrajhiBackgroundService>();
                });
    }
}
