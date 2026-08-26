using System;
using CREDIT.Core.Enum;
using CREDIT. Core.Resources;

namespace CREDIT. Core.Global
{
    public class AppException : Exception
    {
        //public readonly string ErrorNumber;
        public readonly ExceptionEnum ErrorNumber;
        public string ErrorMessage = "";

        public AppException(string errorMessage) : base(errorMessage)
        {
            ErrorMessage = errorMessage;
            ErrorNumber = ExceptionEnum.ModelValidationError;
        }
        public AppException(ExceptionEnum errorNumber, params object?[] args) : base(ResourcesHepler.GetMessage(errorNumber.ToString()))
        {
            this.ErrorNumber = errorNumber;
            ErrorMessage = ResourcesHepler.GetMessage(this.ErrorNumber.ToString());
        }
    }
}
