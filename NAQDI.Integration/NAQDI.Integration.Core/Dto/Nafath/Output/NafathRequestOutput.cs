using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Dto.Nafath.Output
{
    public class NafathRequestOutput
    {
        public string RequestId { set; get; }
        public int StatusCode { set; get; }
        public string Error { set; get; }
    }
}
