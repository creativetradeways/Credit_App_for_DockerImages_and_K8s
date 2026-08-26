using NAQDI.Auth.Core;
using NAQDI.Auth.Core.Dto.Integeration.SMS;
using NAQDI.Auth.Core.Entities.Identity;
using NAQDI.Auth.Core.Enum;
using NAQDI.Auth.Core.Global;
using NAQDI.Auth.Core.Helpers;
using NAQDI.Auth.Core.Inegration.SMS;
using NAQDI.Auth.Core.Repositories.Base;
using NAQDI.Auth.Infrastructure.Helpers;
using NAQDI.Auth.Infrastructure.Identity;
using NAQDI.Auth.Infrastructure.Resources;
using NAQDI.Auth.Infrastructure.SMS;
using System.Reflection;
using System.Runtime;

namespace NAQDI.PrsonalLoanBackgroundService.Api.Providers
{
    public class SmsBackgroundServiceFirst : IHostedService, IDisposable
    {
        private readonly ILogger<SmsBackgroundServiceFirst> _logger;
        private readonly IServiceProvider _services;
        private Timer _timer;
        private readonly AppSettingsConfiguration _appSettings;
        public SmsBackgroundServiceFirst(ILogger<SmsBackgroundServiceFirst> logger,
            IServiceProvider services,
            AppSettingsConfiguration appSettings)
        {
            this._logger = logger;
            this._services = services;
            this._appSettings = appSettings;
        }
        public Task StartAsync(CancellationToken cancellationToken)
        {
            _timer = new Timer(new TimerCallback(Execute),
                null,
                TimeSpan.Zero,
                TimeSpan.FromDays(_appSettings.BackgroundServiceSettings.DueDayes));
            return Task.CompletedTask;
        }
        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation($"Stop");
            return Task.CompletedTask;
        }
        protected async void Execute(object state)
        {
            File.WriteAllText("C:/serviceLog/Sms1-" + Guid.NewGuid() + ".txt", "hi");

            using (var scope = _services.CreateScope())
            {
                IRepository<ApplicationUser<string>> UserRepo = scope.ServiceProvider.GetService<IRepository<ApplicationUser<string>>>();

                ISMSProvider sMSProvider = scope.ServiceProvider.GetService<ISMSProvider>();
                IMailCreator _mailCreator = scope.ServiceProvider.GetService<IMailCreator>();
                IMailSender _mailSender = scope.ServiceProvider.GetService<IMailSender>();

                List<ApplicationUser<string>> users =await UserRepo.GetAllAsync();
                foreach (var user in users)
                {
                    File.WriteAllText("C:/serviceLog/Sms1-" + Guid.NewGuid() + ".txt", "hi " + user.Email);

                    //var smsModel = new SMSRequestDTO
                    //{
                    //    PhoneNumber = user.PhoneNumber,
                    //    MessageBody = ResourcesHepler.GetMessage("Awareness1"),
                    //    ReferenceId = user.ClientId,
                    //    Method = SMSMethodEnum.AwarenessMSG.ToString(),
                    //    Module = AppEnum.PersonalLoan.ToString(),
                    //};
                    //var smsOutput =  sMSProvider.SendSmsBySMSProviderSettings(smsModel).Result;

                    string mailBody = await _mailCreator.CreateMailBody("en", user.Id, Auth.Core.Enum.EN_MailMethodsEnum.Awareness,1, ResourcesHepler.GetMessage("Awareness1"));
                    string subject = await _mailCreator.CreateMailSubject(NAQDI.Auth.Core.Enum.EN_MailMethodsEnum.Awareness);
                    bool res = await _mailSender.SendMailAsync(user.Email, mailBody, subject);

                    File.WriteAllText("C:/serviceLog/Sms1-" + Guid.NewGuid() + ".txt", "hi " + mailBody);


                }
            }
        }
        public void Dispose()
        {

        }
        
    }
}
