using CREDIT.Core.Entities.Lookups;
using System.IO;

namespace CREDIT.Application.DTO.Dto.AccountCreation.Output
{
    public class InitAccountCreationOutput
	{
		public string ReferenceID { get; set; }
		public int ClientIDTypeCode { get; set; }
		public string ClientID { get; set; }
		public string ClientDateOfBirth { get; set; }
		public string ClientFullNameEn { get; set; }
		public string ClientFullNameAr { get; set; }
		public decimal? BaiscMonthlySalary { get; set; }
		public decimal? Allowances { get; set; }
		public int? JobSectorCode { get; set; }
		//public string SocialStatusCode { get; set; }
		//public string NationalityCode { get; set; }
		//public string GenderCode { get; set; }
		//public string MobileNumber { get; set; }
		//public string ClientBuildingNo { get; set; }
		//public string ClientZipCode { get; set; }
		//public string ClientAdditionalNumber { get; set; }
		//public string ClientCityCode { get; set; }
		//public string ClientDistrict { get; set; }
		//public string ClientStreet { get; set; }
		//public string CurrencyCode { get; set; }
		//public string PostCode { get; set; }
		//public string Longitude { get; set; }
		//public string BuildingNumber { get; set; }
		//public string Latitude { get; set; }
		//public string District { get; set; }
		//public string District_L2 { get; set; }
		//public string Street { get; set; }
		//public string City { get; set; }
		//public string City_L2 { get; set; }
		//public string UnitNumber { get; set; }
		//public string Street_L2 { get; set; }

	}
}
