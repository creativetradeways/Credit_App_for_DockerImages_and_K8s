namespace CREDIT.Core.Enum
{
    public enum CanGetFundingEnum
	{
		/*1: Doesn't have ActiveProducts Nor ActiveQuotations
		  2: Has Active Products 
		  3: Has Active Quotations */
		Success = 1,
		HasActiveProducts = 2,
		HasActiveQuotations = 3
    }

}
