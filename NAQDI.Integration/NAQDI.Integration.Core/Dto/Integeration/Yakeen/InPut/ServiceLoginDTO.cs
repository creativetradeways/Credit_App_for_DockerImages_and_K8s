using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace CREDIT.Integration.Core.Dto.Integeration.Yakeen.InPut
{
    public class ServiceLoginDTO
    {
        [JsonProperty("password")]
        public string Password { get; set; }
        
        [JsonProperty("username")]
        public string Username { get; set; }
    }
}
