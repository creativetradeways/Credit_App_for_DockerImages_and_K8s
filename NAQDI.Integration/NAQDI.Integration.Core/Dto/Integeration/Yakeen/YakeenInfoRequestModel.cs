using CREDIT.Integration.Core.Enum;
using CREDIT.Integration.Core.Global;
using System;

namespace CREDIT.Integration.Core.Dto.Integeration.Yakeen
{
    public class YakeenInfoRequestModel
    {
        public static YakeenInfoRequestModel Create(string BirthDate, string ClientId , string Channel, string UserId , string UserName)
        {
            YakeenInfoRequestModel obj = new YakeenInfoRequestModel();                       

            if (string.IsNullOrEmpty(BirthDate) ||
                string.IsNullOrEmpty(ClientId))
            {
                throw new AppException(ExceptionEnum.FieldIsRequired);
            }
          
            obj.ClientId = ClientId; 
            obj.Channel = Channel;
            obj.BirthDate = BirthDate;
            obj.UserId= UserId;
            obj.UserName = UserName;    
            return obj;
        }


        public string ClientId { get; private set; }
        public string BirthDate { private set; get; }
        public string UserId { private set; get; }
        public string UserName { private set; get; }
        public string Channel { private set; get; }


        public readonly string ReferenceNumber;
        public string YakeenUserName = "Bcare_PROD_USR";
        public string YakeenPassword = "Bcare@9143";
        public string YakeenChargeCode = "PROD";
        public string YakeenToken = "yakeen_token";
        public int YakeenDataThresholdNumberOfDaysToInvalidate = 2;

        public YakeenInfoRequestModel()
        {
            ReferenceNumber = Guid.NewGuid().ToString().Replace("-", string.Empty).Substring(0, 15);
        }



    }
}
