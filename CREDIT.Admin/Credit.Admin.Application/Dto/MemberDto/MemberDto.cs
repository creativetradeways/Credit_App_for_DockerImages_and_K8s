
using System;
using System.Collections.Generic;
namespace NQDI.Admin.Application.Dto
{
	public class MemberDto
	{
		public string Id { get; set; }
		public string ClientId { get; set; }
		public string UserName { get; set; }
		public string Email { get; set; }
		public string PhoneNumber { get; set; }
		public string HasProduct { get; set; }
		public string Gender { get; set; }
		public string SocialStatus { get; set; }
		public string IsActive { get; set; }
		public virtual ICollection<UserProducts> UserProducts { get; set; }
		//public virtual ICollection<UserLoanWithDates> UserLoans { get; set; }
		//public virtual ICollection<UserCreditCardWithDates> UserCreditCards { get; set; }
	}
	public class UserProducts
	{
		public long Id { get; set; }
		public string CreateUser { get; set; }
		public string CreateUserName { get; set; }
		public string UpdateUser { get; set; }
		public string UpdateUserName { get; set; }
		public DateTime CreateDate { get; set; }
		public DateTime? UpdateDate { get; set; }
		public bool IsDeleted { get; set; }
		public string DeleteUserId { get; set; }
		public string ExternalId { get; set; }
		public string ReferenceId { get; set; }
		public string UserId { get; set; }
		public string UserName { get; set; }
		public long ProviderId { get; set; }
		public string ProviderName { get; set; }
		public decimal LoanAmount { get; set; }
		public decimal Commission { get; set; }
		public bool IsAmountTransfered { get; set; }
		public DateTime AmountTransferedDate { get; set; }
		public bool IsCommissionTransfered { get; set; }
		public DateTime CommissionTransferedDate { get; set; }
		public int ProductTypeId { get; set; }
		public string QuotationNo { get; set; }
		public decimal TransferAmount { get; set; }
		public DateTime? LoanStartDate { get; set; }
		public DateTime? LoanEndDate { get; set; }
		public bool? IsActive { get; set; }
		public DateTime DeliverProduct { get; set; }
		public bool? IsContractSignedByNafith { get; set; }
		//public virtual ICollection<SignedLoanContractAttachment> SignedLoanContractAttachments { get; set; }
		public DateTime TransferDate { get; set; }
	}
}
