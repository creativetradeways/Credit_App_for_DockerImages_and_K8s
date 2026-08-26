namespace NAQDI.AutoLeasing.Core.Enum
{
    public enum ErrorCodeEnum
    {
        BadRequest = 400,
        Unauthorized = 401,
        UnknownError = 600,
        IncorrectDataMissing = 601,
        DataNotFound = 604
    }
    public enum FormatType
    {
        Image = 1 , //(image/jpeg)- , 
        PDF = 2,//(application/pdf)
        Excel = 3// (application/vnd.ms-excel)
    }
}
