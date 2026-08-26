namespace CREDIT.Integration.Core.Dto.IDto
{
    public interface IPagingInputDto
    {
        int PageNumber { get; set; }
        int PageSize { get; set; }
        string OrderByField { get; set; }
        string OrderType { get; set; }
        string Filter { get; set; }
        public string HiddenFilter { get; set; }
    }
}
