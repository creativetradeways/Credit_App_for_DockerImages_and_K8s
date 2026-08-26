using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using NAQDI.PrsonalLoanBackgroundService.Api.Providers;

namespace NAQDI.Auth.SmsService.Api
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
                }).ConfigureServices(s => {

                    s.AddHostedService<SmsBackgroundServiceFirst>();
                    s.AddHostedService<SmsBackgroundServiceSec>();
                    s.AddHostedService<SmsBackgroundServiceThird>();
                    //s.AddHostedService<NafathBackgroundService>();


                });
    }
}
