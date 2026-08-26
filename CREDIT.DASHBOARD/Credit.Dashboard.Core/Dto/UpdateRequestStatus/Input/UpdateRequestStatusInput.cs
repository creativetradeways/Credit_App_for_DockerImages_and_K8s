
namespace Credit.Dashboard.Core.Dto.UpdateRequestStatus.Input
{
	public class UpdateRequestStatusInput
	{
		public string ReferenceId { get; set; }
		public StatusOfRequest Status {  get; set; }
		public string? ReasonOfDecision {  get; set; }
	}

	public enum StatusOfRequest
	{
		Accept = 0,
		Reject = 1,
		Modify = 2
	}
}
