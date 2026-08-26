using System.Collections.Generic;

namespace NAQDI.Core.Dto.AccountCreation.Output
{
    public class AccountActivationNotificationOutput
	{
        public string ReferenceID { get; set; }
        public int StatusCode { set; get; }
        public List<Errors> Errors { set; get; }
   
    }
}
