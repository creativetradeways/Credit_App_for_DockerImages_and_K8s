using NAQDI.PropertyLoan.Core;

namespace NAQDI.PrsonalLoanBackgroundService.Api.Providers
{
    public class BaseBackgroundService : IHostedService , IDisposable
    {
        private readonly ILogger<BaseBackgroundService> _logger;
        private readonly IServiceProvider _services;
        private Timer _timer;
        private readonly AppSettingsConfiguration _appSettings;
        public BaseBackgroundService(ILogger<BaseBackgroundService> logger, IServiceProvider services,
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
                TimeSpan.FromSeconds(_appSettings.BackgroundServiceSettings.DueSeconds));
            return Task.CompletedTask;
        }
        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation($"Stop");
            return Task.CompletedTask;
        }
        protected virtual async void Execute(object state)
        {
        }
        public void Dispose()
        {
            
        }
    }
}
