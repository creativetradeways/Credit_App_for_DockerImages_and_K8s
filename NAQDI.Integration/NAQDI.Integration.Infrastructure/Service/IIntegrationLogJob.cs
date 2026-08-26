using CREDIT.Integration.Core.Entities.Logging;
using Microsoft.Extensions.Hosting;
using Nest;
using Serilog.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using LogBase = CREDIT.Integration.Core.Entities.Logging.Log;

namespace CREDIT.Integration.Infrastructure.Service
{
    public interface IIntegrationLogJob 
    {
        Task ExecuteAsync();
    }
}
