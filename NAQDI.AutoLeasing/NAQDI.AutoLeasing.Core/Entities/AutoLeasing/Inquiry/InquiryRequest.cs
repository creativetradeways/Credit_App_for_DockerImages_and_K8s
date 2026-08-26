
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Users;
using NAQDI.AutoLeasing.Core.Entities.Base;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Inquiry
{
    [Table(nameof(InquiryRequest))]
    public class InquiryRequest : FullAuditEntity
    {

        [StringLength(15)]
        public string ExternalId { set; get; }
        [StringLength(128)]
        [ForeignKey(nameof(User))]
        public string UserId { get; set; }
        [ForeignKey(nameof(ProductType))]
        public int ProductTypeId { set; get; }
        public ProductType ProductType { set; get; }
        [StringLength(10)]
        public string ClientId { get; set; }
        [ForeignKey(nameof(ClientIdType))]
        public int ClientIdTypeCode { get; set; }
        public ClientIdType ClientIdType { set; get; }

        [StringLength(10)]
        public string ClientDateOfBirth { get; set; }
        [StringLength(50)]
        public string FirstNameAr { get; set; }
        [StringLength(50)]
        public string MiddelNameAr { get; set; }
        [StringLength(50)]
        public string LastNameAr { get; set; }
        [StringLength(50)]
        public string FirstNameEn { get; set; }

        [StringLength(50)]
        public string LastNameEn { get; set; }
        [StringLength(50)]
        public string MiddelNameEn { get; set; }

        [StringLength(10)]
        public string NationalityCode { get; set; }
        [StringLength(1)]
        public string GenderCode { get; set; }
        public decimal BaiscMonthlySalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal OtherExpenses { set; get; }
        public bool TypeOfSalary { get; set; }

        [ForeignKey(nameof(JobSector))]
        public int? JobSectorCode { get; set; }
        public JobSector JobSector { set; get; }


        [ForeignKey(nameof(Education))]
        public int? EducationCode { get; set; }
        public Education Education { get; set; }
        [StringLength(2)]
        [ForeignKey(nameof(SocialStatus))]
        public int SocialStatusCode { get; set; }
        public SocialStatus SocialStatus { get; set; }
        [StringLength(50)]
        public string CompanyName { get; set; }
        [StringLength(50)]
        public string JobPosition { get; set; }

        public bool? EmployeeStatus { get; set; }
        [StringLength(3)]
        public string ClientIdIssuePlaceCode { get; set; }
        [StringLength(50)]
        public string ClientIdIssuePlace { get; set; }
        [StringLength(10)]
        public string ClientIdExpiryDate { get; set; }


        [ForeignKey(nameof(DwellingType))]
        public int TypeOfDwellingCode { get; set; }
        public DwellingType DwellingType { get; set; } 
        public User User { set; get; } 
        public decimal Totalcurrentloansdeduction { set; get; } 
        public int VehicleModelYear { get; set; } 

        [ForeignKey(nameof(VehicleMaker))]
        public int VehicleMakerId { get; set; }
        public VehicleMaker VehicleMaker { get; set; }


        [ForeignKey(nameof(VehicleModel))]
        public int VehicleModelId { get; set; }
        public VehicleModel VehicleModel { get; set; }

        public decimal VehicleValue { get; set; } 
        public string QuotationPdf { get; set; }
        public string StructureNo { get; set; }
		public int FinancePeriod { get; set; }

		

	}
}
