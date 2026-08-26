using System.Collections.Generic;

namespace CREDIT.Core.Entities.NQDI.Statistics
{
	public class RequestStatisticsResult
	{
		public int TotalRequests { get; set; }
		public List<RequestPerProduct> RequestsPerProduct { get; set; }
		public List<RequestPerStatus> RequestsPerStatus { get; set; }
        public int TotalAcceptedRequests { get; set; }
        public int TotalRejectedRequests { get; set; }
        public int TotalModificationRequests { get; set; }
    }

	public class RequestPerProduct
	{
		public int ProductTypeId { get; set; }
		public string ProductType { get; set; }
		public int Count { get; set; }
	}

	public class RequestPerStatus
	{
		public string Status { get; set; }
		public int Count { get; set; }
	}

}
