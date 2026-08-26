namespace CREDIT.Core.Dto.Integraion
{
    public class ServiceDto<TResult>
    {
        public enum ErrorCodes
        {
            Success = 1,//todo: change to zero
            NullResponse,
            UnspecifiedError,
            ServiceError,
            ResFileIsNull,
            ServiceException,
            HttpStatusCodeNotOk
        }
        public ErrorCodes ErrorCode
        {
            get;
            set;
        }
        public string ErrorDescription
        {
            get;
            set;
        }

        public TResult Output { get; set; }
    }
}
