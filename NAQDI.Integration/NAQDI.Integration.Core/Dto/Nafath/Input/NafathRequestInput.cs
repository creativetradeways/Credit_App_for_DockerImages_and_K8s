using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Dto.Nafath.Input
{
    public class NafathRequestInput
    {
        [Required(ErrorMessage ="Nafath TransId required")]
        public string TransId { set; get; } 
        public string ClientId { set; get; } 
    }
}
