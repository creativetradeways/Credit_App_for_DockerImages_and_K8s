using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities. Lookups;
using CREDIT.Core.Entities. Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CREDIT.Core.Entities. AccountCreation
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

