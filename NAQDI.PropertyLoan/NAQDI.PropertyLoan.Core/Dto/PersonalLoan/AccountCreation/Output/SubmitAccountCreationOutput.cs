using System.Collections.Generic;

namespace NAQDI.Core.Dto.AccountCreation.Output
{
    public class SubmitAccountCreationOutput
	{
        public string ReferenceID { get; set; }
        public int StatusCode { set; get; }
        public List<Errors> Errors { set; get; }
        public int AccountStatus { set; get; }
        public string ProductNameAr { set; get; }
        public string ProductNameEn { set; get; }
        public string ProductDescAr { set; get; }
        public string ProductDescEn { set; get; }
        public NafathRequestResponseModel nafathRequestResponseModel { set; get; }
    }
	public class Errors
	{
		public int Code { set; get; }
		public string Message { set; get; }
		public string Field { set; get; }
	}
	public class NafathRequestResponseModel
	{
		public string TransId { get; set; }
		public string Random { get; set; }
	}
}
