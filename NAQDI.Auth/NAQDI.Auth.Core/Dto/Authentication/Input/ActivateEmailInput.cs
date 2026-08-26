using Credit.Shared.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Dto.Authentication.Input
{
    public class ActivateEmailInput
    {
        [Required(ErrorMessage = "Key is Required")]
        //[ActivationKeyValidationAttribute]
        public string Key { set; get; }


        [Required(ErrorMessage = "ProductType is required")]
        public int ProductType { get; set; }
    }
}
