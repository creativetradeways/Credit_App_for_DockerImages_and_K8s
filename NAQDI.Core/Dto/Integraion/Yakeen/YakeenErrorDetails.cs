using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Dto.Integraion.Yakeen
{
    public class YakeenErrorDetails
    {
        public YakeenErrorDetails()
        {
            errorId = Guid.NewGuid();
            isSuccess = true;
            timestamp = DateTime.Now;
        }
        public bool isSuccess { get; set; }
        public Guid errorId { get; set; }
        public YakeenErrorCodes errorCode { get; set; }
        public string errorTitle { get; set; }
        public string errorMessage { get; set; }
        public DateTime timestamp { get; set; }
        public int VerificationRetryAfterSecond { get; set; }
    }
    public enum YakeenErrorCodes
    {
        Success = 1,
        GenericError = 2,
        InValidInputData,
        birthDateG,
        channel,
        companyNo,
        customNo,
        dateString,
        FailSerializeObject,
        iqama,
        lang,
        modelYear,
        nin,
        ownerID,
        vehicleSequenceNo,
        VehicleOwnerNinIsNull,
        NationalIdIsNull,
        OwnerIDIsNull,
        IqamaIsNull,
        DateOfBirthIsNull,
        DateStringIsNull,
        VehicleSequenceNoIsNull,
        CustomNoIsNull,
        ModelYearIsNull,
        ChannelIsNull,
        LanguageIsNull,
        CatchError,
        ResponseIsNull,
        TokenIsNull,
        MissingData,
        ServiceException,
        ServiceIsDown,
        NullResponse,
        YakeenIbanServiceDown = 101,
        BankValidationFailed = 102,
        InvalidFormateIban = 103,
        ServiceInBreakeingMode = 300,
        YakeenError = 400,
        TooManyRequests = 429,
        YakeenLocalServiceDown = 503,
    }
}
