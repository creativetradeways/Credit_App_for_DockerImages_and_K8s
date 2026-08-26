using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Application.Services.SMS
{
    public enum ESTCSmsResponse
    {
        Success = 0,
        VariablesMissing,
        InvalidLoginInfo,
        ExceedNumberOfSendersAllowed,
        SenderNameIsActiveOrUnderActivationOrRefused,
        InvalidSenderNameLength,
        SenderNameShouldBeInEnglishOrNumber,
        SenderNameIsAlreadyActivatedOrNotFound,
        ActivationCodeIsNotCorrect,
        YouReachMaximumNumberOfAttemptsSenderNameIsLocked,
        MsgBodyIsEmpty,
        BalanceIsNotEnough,
        MsgDuplicated,
        SenderNameIsMissingOrIncorrect,
        MobileNumbersIsNotCorrect,
        MsgLengthIsTooLong,
        InvalidSenderName,
        SenderNameShouldEndedWithAD,
        MaximumAllowedSizeOfUploadedFileIs5MB,
        FileExtensionNotAllowed,
        SenderTypeShouldBeNormalOrWhitelistOnly,
        PleaseUsePOSTMethod,
        GenericError
    }
}
