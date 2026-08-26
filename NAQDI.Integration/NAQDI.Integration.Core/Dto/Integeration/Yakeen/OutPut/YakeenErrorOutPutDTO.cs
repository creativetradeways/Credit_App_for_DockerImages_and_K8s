using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut
{
    public class YakeenErrorOutPutDTO
    {
        public string errorId { get; set; }
        public ErrorDetail errorDetail { get; set; }
    }

    public class ErrorDetail
        {
            public string errorCode { get; set; }
            public string errorTitle { get; set; }
            public string errorMessage { get; set; }
            public DateTime timestamp { get; set; }
        }

  
    }

