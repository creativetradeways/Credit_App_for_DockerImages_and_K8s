using CREDIT.Integration.Core.Enum;


namespace CREDIT.Integration.Core.Dto.Nafath.Input
{
    public class GetNafathStatusInput
    {
        //[Required(ErrorMessage = "Client Id Is Required")]
        public string ClientId { get; set; }
        public NafathServiceEnum Nafathservice { set; get; }
    }
}
