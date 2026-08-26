using NAQDI.AutoLeasing.Core;
using NAQDI.AutoLeasing.Application.Services.UseCases;

namespace NAQDI.AutoLeasingBackgroundService.Api.Providers
{
    public class AlarabiBackgroundService : BaseBackgroundService
    {
        private readonly IServiceProvider _services;
        private bool _isRunning = false;
        public AlarabiBackgroundService(ILogger<BaseBackgroundService> logger, IServiceProvider services,
            AppSettingsConfiguration appSettings) 
            : base(logger, services , appSettings)
        {
            this._services= services;

        }
        protected override void Execute(object state)
        {
            if (!_isRunning)
            {
                this._isRunning = true;
                 
                using (var scope = _services.CreateScope())
                {
                    IFinalApprovalRequestService finalApproval = scope.ServiceProvider.GetService<IFinalApprovalRequestService>();
                   //finalApproval.SubmitFinalApprovalRequest("Alahli" );
                }
                this._isRunning = false;
            }
        }
    }
}
