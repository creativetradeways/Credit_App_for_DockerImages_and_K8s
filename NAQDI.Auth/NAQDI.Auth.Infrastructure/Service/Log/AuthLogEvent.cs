using MediatR;
using CREDIT.Auth.Core.Entities.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 

namespace CREDIT.Auth.Infrastructure.Service.Log
{
    public class AuthLogEvent : INotification
    {
        public ILog Log { get; set; }
    }
}
