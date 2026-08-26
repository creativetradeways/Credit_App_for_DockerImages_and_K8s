using Credit.Shared.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Dto.Authentication.OutPut
{
    public class GetUserInfoOutput
    {
        public static GetUserInfoOutput Create(string UserName, string UserPhone, string UserMail, bool? EmailConfirmed=null)
        {
            GetUserInfoOutput obj = new GetUserInfoOutput();
            obj.UserPhone = UserPhone;
            obj.UserName = UserName;
            obj.UserMail= UserMail;
            obj.EmailConfirmed = EmailConfirmed.Value;
            return obj;
        }

        [StringValidation]
        public string UserName { get; private set; }


        [PhoneValidation]
        public string UserPhone { get; private set; }


        [EmailValidation]
        public string UserMail { get; private set; }


        [EmailValidation]
        public bool EmailConfirmed { get; private set; }

        public int ProductType{ get;private set; }


    }
}
