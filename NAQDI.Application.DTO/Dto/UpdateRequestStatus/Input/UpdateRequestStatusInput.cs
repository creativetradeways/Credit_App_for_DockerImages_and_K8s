using CREDIT.Core.Enum;

namespace CREDIT.Application.DTO.Dto.UpdateRequestStatus.Input
{
	public class UpdateRequestStatusInput
	{
		public string ReferenceId { get; set; }
		public RequestStatusEnum? Status {  get; set; }
		public string ReasonOfDecision {  get; set; }
	}


}
