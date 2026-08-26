using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Dto.Integeration.Nafath
{
    public class SendNafathResponseModel
    {
        public string TransId { set; get; }
        public string Random { set; get; }
        public bool Development { set; get; }
        public bool IsBlocked { set; get; }

    }
}
