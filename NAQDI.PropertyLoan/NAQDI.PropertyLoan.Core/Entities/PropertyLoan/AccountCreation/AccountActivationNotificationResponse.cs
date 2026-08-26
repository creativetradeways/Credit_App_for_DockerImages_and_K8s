using NAQDI.Core.Entities.Base;
using NAQDI.Core.Entities.PropertyLoan.Lookups;
using NAQDI.Core.Entities.PropertyLoan.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace NAQDI.Core.Entities.PropertyLoan.AccountCreation
{
	[Table(nameof(AccountActivationNotificationResponse))]
	public class AccountActivationNotificationResponse : FullAuditEntity
	{
		[StringLength(15)]
		public string ReferenceID { set; get; }
		public int StatusCode { set; get; }
		[StringLength(int.MaxValue, MinimumLength = 3)]
		public string ErrorMessage { set; get; }
	}
}

