namespace CREDIT.Integration.Core.Dto.IDto
{
    public interface IUserPagingInputDto:IPagingInputDto
    {
        public long? DepartmentId { get; set; }

    }
}
