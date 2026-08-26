using CREDIT.Integration.Core.Enum;
using System.ComponentModel.DataAnnotations.Schema;


namespace CREDIT.Integration.Core.Dto.Integeration.Nafath
{
    public class SendNafathRequestModel
    {
        [NotMapped]
        public int ProductType { get; set; }         
        public string nationalId { set; get; }
        public string service { set; get; }
        public NafathServiceEnum Nafathservice { set; get; }
    }
}
