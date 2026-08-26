//using NAQDI.Auth.Core;
//using NAQDI.Auth.Core.Dto.Integeration.Nafath;
//using NAQDI.Auth.Core.Dto.Integeration.SMS;
//using NAQDI.Auth.Core.Entities.Integeration.Nafath;
//using NAQDI.Auth.Core.Enum;
//using NAQDI.Auth.Core.Global;
//using NAQDI.Auth.Core.Helpers;
//using NAQDI.Auth.Core.Inegration.SMS;
//using NAQDI.Auth.Core.Repositories.Base;
//using NAQDI.Auth.Core.Repositories.Integration.Nafath;
//using NAQDI.Auth.Core.Services.Integration;
//using NAQDI.Auth.Core.Services.UseCases;
//using NAQDI.Auth.Infrastructure.Helpers;
//using NAQDI.Auth.Infrastructure.Identity;
//using NAQDI.Auth.Infrastructure.Resources;
//using NAQDI.Auth.Infrastructure.SMS;
//using System.Reflection;
//using System.Runtime;

//namespace NAQDI.PrsonalLoanBackgroundService.Api.Providers
//{
//    public class NafathBackgroundService : IHostedService, IDisposable
//    {
//        private readonly ILogger<NafathBackgroundService> _logger;
//        private readonly IServiceProvider _services;
//        private Timer _timer;
//        private readonly AppSettingsConfiguration _appSettings;
//        public NafathBackgroundService(ILogger<NafathBackgroundService> logger,
//            IServiceProvider services,
//            AppSettingsConfiguration appSettings)
//        {
//            this._logger = logger;
//            this._services = services;
//            this._appSettings = appSettings;
//        }
//        public Task StartAsync(CancellationToken cancellationToken)
//        {
//            _timer = new Timer(new TimerCallback(Execute),
//                null,
//                TimeSpan.Zero,
//                TimeSpan.FromDays(_appSettings.BackgroundServiceSettings.DueDayes));
//            return Task.CompletedTask;
//        }
//        public Task StopAsync(CancellationToken cancellationToken)
//        {
//            _logger.LogInformation($"Stop");
//            return Task.CompletedTask;
//        }
//        protected async void Execute(object state)
//        {
//            using (var scope = _services.CreateScope())
//            {
//                INafathService nafathService = scope.ServiceProvider.GetService<INafathService>();
//                INotificationService notificationService  = scope.ServiceProvider.GetService<INotificationService>();
//                INafathRequestRepository nafathrepo = scope.ServiceProvider.GetService<INafathRequestRepository>();
//                List<NafathRequest> pendingRequests =  nafathrepo.GetAllPending();

//                foreach (var item in pendingRequests)
//                {
//                    var model = new RetriveRequestStatusRequestModel
//                    {
//                        NationalId = item.NationalId,
//                        Random = item.Random,
//                        TransId = item.TransId
//                    };
//                    var output =await nafathService.RetriveRequestStatus(model, "background", item.CreateUser);
//                    if(output.ErrorCode == Auth.Core.Dto.IDto.BaseOutput<RetriveRequestStatusResponseModel>.ErrorCodes.Success)
//                    {
//                        await notificationService.SentNafathToUser(output.Result.Status.ToString() , item.CreateUser);
//                    }
//                }
//            }
//        }
//        public void Dispose()
//        {

//        }

//    }
//}
