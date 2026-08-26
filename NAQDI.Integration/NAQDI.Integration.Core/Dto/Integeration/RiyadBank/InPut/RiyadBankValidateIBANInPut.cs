namespace CREDIT.Integration.Core.Dto.Integeration.RiyadBank.InPut
{
    public class RiyadBankValidateIBANInPut
    {
        public RiyadBankHeader Header { get; set; }
        public string IBAN { get; set; }
        public string UserID { get; set; }
       
    }
}

