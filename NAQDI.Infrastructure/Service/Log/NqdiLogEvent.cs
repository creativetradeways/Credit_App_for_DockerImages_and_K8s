using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Core.Entities.Logs.Logging;

namespace CREDIT.Infrastructure.Service.Log
{
    public class NqdiLogEvent : INotification
    {
        public ILog Log { get; set; }
    }
}
