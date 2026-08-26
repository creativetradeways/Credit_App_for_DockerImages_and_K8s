using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Dto.Integeration.Simah.OutPut
{
    public class SimahLoginOutPutDTO
    {
        public bool isSuccess { get; set; }
        public Data data { get; set; }
        public string message { get; set; }
    }
    public class Data
    {
        public string token { get; set; }
    }

}
