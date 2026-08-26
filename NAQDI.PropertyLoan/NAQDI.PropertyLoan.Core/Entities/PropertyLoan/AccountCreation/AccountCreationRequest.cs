using NAQDI.Core.Entities.Base;
using NAQDI.Core.Entities.PropertyLoan.Lookups;
using NAQDI.Core.Entities.PropertyLoan.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace NAQDI.Core.Entities.PropertyLoan.AccountCreation
{
	[Table(nameof(AccountCreationRequest))]
	public class AccountCreationRequest : FullAuditEntity
	{
		[StringLength(15)]
		public string ReferenceID { set; get; }
		[StringLength(128)]
		[ForeignKey(nameof(User))]
		public string UserId { get; set; }
		[ForeignKey(nameof(ProductType))]
		public int ProductTypeId { set; get; }
		public ProductType ProductType { set; get; }
		[StringLength(10)]
		public string ClientID { get; set; }
		[ForeignKey(nameof(ClientIdType))]
		public int ClientIDTypeCode { get; set; }
		public ClientIdType ClientIdType { set; get; }
		[StringLength(10)]
		public string ClientDateOfBirth { get; set; }
		[StringLength(10)]
		public string NationalityCode { get; set; }
		[StringLength(1)]
		public string GenderCode { get; set; }
		public decimal BaiscMonthlySalary { get; set; }
		public decimal Allowances { get; set; }
		[ForeignKey(nameof(JobSector))]
		public int? JobSectorCode { get; set; }
		public JobSector JobSector { set; get; }
		[StringLength(2)]
		[ForeignKey(nameof(SocialStatus))]
		public int SocialStatusCode { get; set; }
		public SocialStatus SocialStatus { get; set; }
		[StringLength(200)]
		public string ClientFullNameEn { get; set; }
		[StringLength(200)]
		public string ClientFullNameAr { get; set; }
		[StringLength(20)]
		public string MobileNumber { get; set; }
		[StringLength(10)]
		public string ClientBuildingNo { get; set; }
		[StringLength(10)]
		public string ClientZipCode { get; set; }
		[StringLength(10)]
		public string ClientAdditionalNumber { get; set; }
		[StringLength(10)]
		public string ClientCityCode { get; set; }
		[StringLength(50)]
		public string ClientDistrict { get; set; }
		[StringLength(50)]
		public string ClientStreet { get; set; }
		[StringLength(10)]
		public string CurrencyCode { get; set; }
		[StringLength(10)]
		public string PostCode { get; set; }
		[StringLength(50)]
		public string Longitude { get; set; }
		[StringLength(10)]
		public string BuildingNumber { get; set; }
		[StringLength(50)]
		public string Latitude { get; set; }
		[StringLength(50)]
		public string District { get; set; }
		[StringLength(50)]
		public string District_L2 { get; set; }
		[StringLength(50)]
		public string Street { get; set; }
		[StringLength(50)]
		public string City { get; set; }
		[StringLength(50)]
		public string City_L2 { get; set; }
		[StringLength(10)]
		public string UnitNumber { get; set; }
		[StringLength(50)]
		public string Street_L2 { get; set; }
	}
}
