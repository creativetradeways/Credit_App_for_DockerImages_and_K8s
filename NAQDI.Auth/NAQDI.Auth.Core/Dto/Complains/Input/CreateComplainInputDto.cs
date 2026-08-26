
using Credit.Shared.Attributes;
using CREDIT.Auth.Core.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Dto.Complains.Input
{ 
    public class CreateComplainInputDto :Entity
    {
        [StringValidation]
        public string Name { set; get; }
        

        [EmailValidation]
        public string Email { set; get; }


        [PhoneValidation]
        public string Phone { set; get; }


        public int ProductType { set; get; }


        [StringValidation]
        public string Text { set; get; }

    }
}
