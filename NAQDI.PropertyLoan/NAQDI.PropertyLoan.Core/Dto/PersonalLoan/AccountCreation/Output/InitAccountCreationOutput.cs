
using NAQDI.Core.Entities.PropertyLoan.Lookups;
using System.IO;

namespace NAQDI.Core.Dto.AccountCreation.Output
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
		 

	}
}
