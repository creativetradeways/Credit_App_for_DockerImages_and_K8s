using CREDIT.Core.Entities.NQDI.Statistics;
using System.Collections.Generic;

namespace CREDIT.Application.DTO.Dto.Statistics.Output
{
	public class RequestStatisticsResultOutput
	{
		public int TotalRequests { get; set; }
        public int TotalAcceptedRequests { get; set; }
        public int TotalRejectedRequests { get; set; }
        public int TotalModificationRequests { get; set; }
        public List<RequestPerProduct> RequestsPerProduct { get; set; }
		public List<RequestPerStatus> RequestsPerStatus { get; set; }
	}
}
