using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities. Lookups;
using CREDIT.Core.Entities. Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CREDIT.Core.Entities. AccountCreation
{
	[Table(nameof(AccountCreationRequest))]
	public class AccountCreationRequest : FullAuditEntity
	{

		public static AccountCreationRequest Create(decimal Allowances, decimal BaiscMonthlySalary, int JobSectorCode, string ReferenceID, string ClientID,
			string ClientDateOfBirth, string ClientFullNameEn, string ClientFullNameAr, string MobileNumber, int SocialStatusCode, string GenderCode,
			string ClientCityCode, string ClientBuildingNo, string ClientZipCode, string ClientAdditionalNumber, string ClientDistrict, string ClientStreet,
			string PostCode, string City, string Longitude, string Latitude, string District_L2, string Street, string City_L2, string UnitNumber, string Street_L2)
        {
            AccountCreationRequest obj = new AccountCreationRequest();
			obj.Allowances = Allowances;
			obj.BaiscMonthlySalary = BaiscMonthlySalary;
			obj.JobSectorCode = JobSectorCode;
			obj.ReferenceID = ReferenceID;
			obj.ClientID = ClientID;
			obj.ClientDateOfBirth = ClientDateOfBirth;
			obj.ClientFullNameEn = ClientFullNameEn;
			obj.ClientFullNameAr = ClientFullNameAr;
			obj.MobileNumber = MobileNumber;
			obj.SocialStatusCode = SocialStatusCode;
			obj.GenderCode = GenderCode;
			obj.ClientCityCode = ClientCityCode;
			obj.ClientBuildingNo = ClientBuildingNo;
			obj.ClientZipCode = ClientZipCode;
			obj.ClientAdditionalNumber = ClientAdditionalNumber;
			obj.ClientDistrict = ClientDistrict;
			obj.ClientStreet = ClientStreet;
			obj.PostCode = PostCode;
			obj.City = City;
			obj.Longitude = Longitude;
			obj.Latitude = Latitude;
			obj.District_L2 = District_L2;
			obj.Street = Street;
			obj.City_L2 = City_L2;
			obj.UnitNumber = UnitNumber;
			obj.Street_L2 = Street_L2;

            return obj;

        }
        [StringLength(15)]
		public string ReferenceID {private set; get; }
		[StringLength(128)]
		[ForeignKey(nameof(User))]
		public string UserId { get; private set; }
		[ForeignKey(nameof(ProductType))]
		public int ProductTypeId { private set; get; }
		public ProductType ProductType { set; get; }
		[StringLength(10)]
		public string ClientID { get; private set; }
		[ForeignKey(nameof(ClientIdType))]
		public int ClientIDTypeCode { get; private set; }
		public ClientIdType ClientIdType { set; get; }
		[StringLength(10)]
		public string ClientDateOfBirth { get; private set; }
		[StringLength(10)]
		public string NationalityCode { get; private set; }
		[StringLength(1)]
		public string GenderCode { get; private set; }
		public decimal BaiscMonthlySalary { get; private set; }
		public decimal Allowances { get; private set; }
		[ForeignKey(nameof(JobSector))]
		public int? JobSectorCode { get; private set; }
		public JobSector JobSector { set; get; }
		[StringLength(2)]
		[ForeignKey(nameof(SocialStatus))]
		public int SocialStatusCode { get; private set; }
		public SocialStatus SocialStatus { get; set; }
		[StringLength(200)]
		public string ClientFullNameEn { get; private set; }
		[StringLength(200)]
		public string ClientFullNameAr { get;	private set; }
		[StringLength(20)]
		public string MobileNumber { get; private set; }
		[StringLength(10)]
		public string ClientBuildingNo { get; private set; }
		[StringLength(10)]
		public string ClientZipCode { get; private set; }
		[StringLength(10)]
		public string ClientAdditionalNumber { get; private set; }
		[StringLength(10)]
		public string ClientCityCode { get; private set; }
		[StringLength(50)]
		public string ClientDistrict { get; private set; }
		[StringLength(50)]
		public string ClientStreet { get; private set; }
		[StringLength(10)]
		public string CurrencyCode { get; private set; }
		[StringLength(10)]
		public string PostCode { get; private set; }
		[StringLength(50)]
		public string Longitude { get; private set; }
		[StringLength(10)]
		public string BuildingNumber { get; private set; }
		[StringLength(50)]
		public string Latitude { get; private set; }
		[StringLength(50)]
		public string District { get; private set; }
		[StringLength(50)]
		public string District_L2 { get; private set; }
		[StringLength(50)]
		public string Street { get; private set; }
		[StringLength(50)]
		public string City { get; private set; }
		[StringLength(50)]
		public string City_L2 { get; private set; }
		[StringLength(10)]
		public string UnitNumber { get; private set; }
		[StringLength(50)]
		public string Street_L2 { get; private set; }
	}
}
