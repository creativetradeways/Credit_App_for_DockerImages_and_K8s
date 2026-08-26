namespace CREDIT.Integration.Core.Dto.IDto
{
    public class BaseOutput<TResult>
    {
        public enum ErrorCodes
        {
            Success = 1,
            ServerException = 2,
            NotFound = 3,
            Failed = 4,
            IncompleteData = 5,
            InvalidData = 6,
            BlockUser = 7,
        }
        public ErrorCodes ErrorCode { get; set; }
        public string ErrorDescription { get; set; }
        public TResult Result { get; set; }
    }
}