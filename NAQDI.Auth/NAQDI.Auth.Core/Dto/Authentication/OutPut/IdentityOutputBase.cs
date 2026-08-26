using System.Text.Json.Serialization;

namespace CREDIT.Auth.Core.Dto.Authentication.OutPut
{
    public class IdentityOutputBase<TResult>
    {
        public enum ErrorCodes
        {
            Success = 1,
            ServerException = 2,
            NotSuccess = 3,
            NotValid = 4,
            PhoneNumberNotConfirmed = 5,
            IncompleteData = 6,
            Failed = 7,
            InvalidPhone = 8,
            NotFound = 9,
            DuplicateUserName = 10,
            PasswordTooShort = 11,
            RepeatedMobile = 12,
            InvalidToken = 13,
            FailSendingMail = 14,
            DuplicatePhoneNumber = 15,
            DuplicateNin = 16,
            PasswordError = 17,
            InvalidEMail = 18,
            EMailNotConfirmed = 19,
            InvalidOtp = 20,
            ErrorSendOtp = 21,
            UserBlocked = 22,
            OtpSentSuccessfully = 23,
            EmailSentSuccessfully = 24,

        }
        public ErrorCodes ErrorCode { get; set; }
        public string ErrorDescription { get; set; }
        [JsonIgnore]
        public string LogDescription { get; set; }

        public TResult Result { get; set; }
    }
}
