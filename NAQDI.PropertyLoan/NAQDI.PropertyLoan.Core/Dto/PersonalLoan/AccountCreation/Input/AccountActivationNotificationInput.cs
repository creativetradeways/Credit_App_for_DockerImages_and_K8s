using NAQDI.Core.Dto.AccountCreation.Output;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace NAQDI.Core.Dto.AccountCreation.Input
{
	public class AccountActivationNotificationInput
	{
		public string ReferenceID { get; set; }
		public int StatusCode { set; get; }
		public List<Errors> Errors { set; get; }
		public int AccountStatus { set; get; }
		public string ProductNameAr { set; get; }
		public string ProductNameEn { set; get; }
		public string ProductDescAr { set; get; }
		public string ProductDescEn { set; get; }
	}
}
