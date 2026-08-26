namespace NQDI.Admin.Application.Enums
{
	public enum NotificationTypeEnum : int
	{
		NewClientRegistered = 1,
		NewClientAssigned,
		ClientTypeloss,
		ClientTypeReview,
		NewSalesRequestCreated,
		NewSalesRequestAssigned,
		NewSalesRequestToAssign,
		SalesRequestAssignedToQuotation
	}
}
