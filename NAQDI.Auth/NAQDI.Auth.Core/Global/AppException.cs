using System;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Resources;

namespace CREDIT.Auth.Core.Global
{
    public class AppException : Exception
    {
        public readonly AuthExceptionEnum ErrorNumber;

        public string ErrorMessage = "";
        public AppException(string errorMessage) : base(errorMessage)
        {
            ErrorMessage  = errorMessage; 
            ErrorNumber = AuthExceptionEnum.ModelValidationError;
        }
        public AppException(AuthExceptionEnum errorNumber, params object?[] args) : base()
        {
            this.ErrorNumber = errorNumber; 
            ErrorMessage   =  ResourcesHepler.GetMessage(this.ErrorNumber.ToString());  
        } 
    }
}
