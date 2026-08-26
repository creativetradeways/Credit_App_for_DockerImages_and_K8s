using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Dto.Integraion.Yakeen
{
    public class IbanInfo
    {
        [JsonProperty("iban")]
        public string Iban { get; set; }
        [JsonProperty("logo")]
        public string Logo { get; set; }
        [JsonProperty("bankAr")]
        public string BankAr { get; set; }
        [JsonProperty("bankEn")]
        public string BankEn { get; set; }
    }
}
