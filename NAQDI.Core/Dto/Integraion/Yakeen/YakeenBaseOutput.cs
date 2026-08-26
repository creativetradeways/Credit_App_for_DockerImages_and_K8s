using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Dto.Integraion.Yakeen
{
    public class YakeenBaseOutput<TResult>
    {
        public YakeenBaseOutput()
        {
            errorDetails = new YakeenErrorDetails();
        }
        public TResult ResultItem { get; set; }
        public int RemainingCount { get; set; }
        public List<TResult> ResultList { get; set; }
        public YakeenErrorDetails errorDetails { get; set; }
    }
}
