

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Dto.Integeration.RiyadBank.OutPut
{
    public class RiyadBankAcceptRejectFinalOfferOutPut
    {
        public int Status { get; set; }
        public string Message { get; set; }
        public ResponseData Response { get; set; }
    }

    public class ResponseData
    {
        public List<RiyadBankErrorDetail> Errors { get; set; }
        public RiyadBankHeader Header { get; set; }        // Optional — present in some responses
        public string Status { get; set; }        // Optional — present in some responses
        public string Message { get; set; }       // Optional — present in some responses
    }


}
