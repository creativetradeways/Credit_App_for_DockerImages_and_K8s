using System;
namespace NQDI.Admin.Application.Enums
{
	[Flags]
	public enum ExternalNotificationTypeEnum
	{
		SMS = 0,
		Call = 1,
		Email = 2,
		Whats = 4
	}
}
