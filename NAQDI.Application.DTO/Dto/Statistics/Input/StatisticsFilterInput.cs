using CREDIT.Core.Enum;
using System;

namespace CREDIT.Application.DTO.Dto.Statistics.Input
{
	public class StatisticsFilterInput
	{
		//public int? ProviderId { get; set; }
		public TimeFrame? TimeFrame { get; set; }  // "day", "week", "month", etc.
		public int? TimeValue { get; set; }  // How many days/weeks/months.
		public DateTime? StartDate { get; set; } 
		public DateTime? EndDate { get; set; }
	}
}
