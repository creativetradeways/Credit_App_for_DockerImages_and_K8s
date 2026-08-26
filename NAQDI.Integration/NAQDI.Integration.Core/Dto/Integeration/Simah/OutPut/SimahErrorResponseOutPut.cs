using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Dto.Integeration.Simah.OutPut
{
    public class SimahErrorResponseOutPut
    {
        public Errors errors { get; set; }
        public string title { get; set; }
        public int status { get; set; }
        public string detail { get; set; }
        public string instance { get; set; }
    }

    public class Errors
    {
        public List<string> errors { get; set; }
    }
}
