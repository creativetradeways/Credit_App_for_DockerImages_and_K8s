using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Infrastructure.Integration
{
    public class YakeenHeader
    {

        public Dictionary<string, string> headers = new Dictionary<string, string>
                     {
                     {  "app-id", "6a8020cb" },
                     { "app-key", "4a5cf5aa0d113fbbe560ec714a043e67" },
                     {"usage-code", "USC60004"}
                     };

        public Dictionary<string, string> loginheaders = new Dictionary<string, string>
                     {
                     {  "app-id", "6a8020cb" },
                     { "app-key", "4a5cf5aa0d113fbbe560ec714a043e67" }
            };
    }
}
