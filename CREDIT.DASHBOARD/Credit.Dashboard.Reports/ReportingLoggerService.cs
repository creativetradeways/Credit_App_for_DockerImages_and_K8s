using DevExpress.XtraReports.Web.ClientControls;
using Serilog;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace Credit.Dashboard.Reports.Server
{
    public class ReportingLoggerService : LoggerService
    {
        readonly ILogger logger;
        public ReportingLoggerService(ILogger logger)
        {
            this.logger = logger;
        }
        public override void Error(Exception exception, string message)
        {
            var logMessage = $"[{DateTime.Now}]: Exception occurred. Message: '{message}'. Exception Details:\r\n{exception}";
            logger.LogError(exception, message);
            Serilog.Log.Error(logMessage);
        }

        public override void Info(string message)
        {
            logger.LogInformation(message);
            Serilog.Log.Information(message);
        }
    }
}
