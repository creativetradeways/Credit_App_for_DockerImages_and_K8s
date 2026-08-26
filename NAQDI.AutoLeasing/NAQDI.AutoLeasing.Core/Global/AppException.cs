using System;
using NAQDI.AutoLeasing.Core.Enum;
using NAQDI.AutoLeasing.Core.Resources;

namespace NAQDI.AutoLeasing.Core.Global
{
    public class AppException : Exception
    { 
        public readonly ExceptionEnum ErrorNumber;
        public string ErrorMessage  = ""; 

        public AppException(string errorMessage) : base(errorMessage)
        {
            ErrorMessage = errorMessage;
            ErrorNumber = ExceptionEnum.ModelValidationError;
        }
        public AppException(ExceptionEnum errorNumber, params object?[] args) : base()
        {
            this.ErrorNumber = errorNumber;
            ErrorMessage = ResourcesHepler.GetMessage(this.ErrorNumber.ToString());             
        }
    }
}
