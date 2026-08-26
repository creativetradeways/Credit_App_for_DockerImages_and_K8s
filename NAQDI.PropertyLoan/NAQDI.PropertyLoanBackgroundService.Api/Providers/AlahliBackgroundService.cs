using NAQDI.PropertyLoan.Core;
using NAQDI.PropertyLoan.Application.Services.UseCases;
using NAQDI.PropertyLoan.Core.UnitOfWork;

namespace NAQDI.PrsonalLoanBackgroundService.Api.Providers
{
    public class AlahliBackgroundService : BaseBackgroundService
    {
        private readonly IServiceProvider _services;
        private bool _isRunning = false;
        public AlahliBackgroundService(ILogger<BaseBackgroundService> logger, IServiceProvider services,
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

                //File.WriteAllText("C:/serviceLog/AlahliLog_" + Guid.NewGuid() + ".txt", "Alahli task started at " + DateTime.Now);
                using (var scope = _services.CreateScope())
                {
                    IFinalApprovalRequestService finalApproval = scope.ServiceProvider.GetService<IFinalApprovalRequestService>();
                
                    finalApproval.SubmitFinalApprovalRequest("Alahli");
                }
                this._isRunning = false;
            }
        }
    }
}
