using CREDIT.Core.Entities.Logs.Logging;
using CREDIT. Core.Entities.Logs.Providers;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.AutoLeasing.Core.Entities.Logs.Providers;

[Table(nameof(AljaziraIntegration))]
public class AljaziraIntegration : CREDIT.Core.Entities.Logs.Providers.IntegrationBase , ILog
{

}

