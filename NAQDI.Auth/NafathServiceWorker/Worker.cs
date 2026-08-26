using NAQDI.Auth.Application.Services.UseCases;
using NAQDI.Auth.Core.Services.Integration;

namespace NafathServiceWorker
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly INafathService _nafathService;
        private readonly INotificationService _notificationService;

        public Worker(ILogger<Worker> logger, INafathService nafathService , INotificationService notificationService)
        {
            _logger = logger;
            _nafathService = nafathService;
            _notificationService   = notificationService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                 _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                _nafathService.GetPendingStatus(); 
                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}