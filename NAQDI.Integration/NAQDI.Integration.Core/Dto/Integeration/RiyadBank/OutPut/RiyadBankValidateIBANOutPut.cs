using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Dto.Integeration.RiyadBank.OutPut
{
    public class RiyadBankValidateIBANOutPut
    {
        public int Status { get; set; }
        public string Message { get; set; }
        public IBANValidationResponse Response { get; set; }
    }

    public class IBANValidationResponse
    {
        public object Errors { get; set; }   
        public RiyadBankHeader Header { get; set; }
        public bool Valid { get; set; }
    }

}



