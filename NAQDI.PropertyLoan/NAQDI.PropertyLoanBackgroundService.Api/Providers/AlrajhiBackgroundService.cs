using NAQDI.PropertyLoan.Core;
using NAQDI.PropertyLoan.Application.Services.UseCases;
using NAQDI.PropertyLoan.Core.UnitOfWork;

namespace NAQDI.PrsonalLoanBackgroundService.Api.Providers
{
    public class AlrajhiBackgroundService : BaseBackgroundService
    {
        private readonly IServiceProvider _services;
        private bool _isRunning = false;
        public AlrajhiBackgroundService(ILogger<BaseBackgroundService> logger, IServiceProvider services,
            AppSettingsConfiguration appSettings) 
            : base(logger, services , appSettings)
        {
            this._services= services;

        }
        protected override void Execute(object state)
        {
            try
            {
                if (!_isRunning)
                {
                    this._isRunning = true;
                    File.WriteAllText("C:/serviceLog/AlrajhiLog_" + Guid.NewGuid() + ".txt", "Alrajhi task started at " + DateTime.Now);
                    using (var scope = _services.CreateScope())
                    {
                        IFinalApprovalRequestService finalApproval = scope.ServiceProvider.GetService<IFinalApprovalRequestService>();
 
                        finalApproval.SubmitFinalApprovalRequest("Alrajhi");
                    }
                    this._isRunning = false;
                }
            }
            catch (Exception ex)
            {
                File.WriteAllText("C:/serviceLog/AlrajhiException_" + Guid.NewGuid() + ".txt", ex.ToString());
                this._isRunning = false;
            }
        }
    }
}
