using CREDIT.Core.Dto.Integraion.Wathq;
using CREDIT.Core.Entities.Watheq;
using CREDIT.Core.Enum;
using System.Collections.Generic;

namespace CREDIT.Application.DTO.Dto.Inquiry.Output
{
    public class SubmitInquiryOutputDto
    {
        public string ExternalId { get; set; }
        public bool IsInitial { set; get; }
        public bool Status { set; get; }
        public int Remaining { set; get; }
        public List<VehicleDetailOutputDto> VehicleDetails { set; get; }
        public bool IsSayarahData { get; set; }
        public bool IsPropertyData { get; set; }
        public SourceOfPropertyEnum SourceOfProperty { get; set; }
        public List<AqarDetailsOutputDto> AqarDetails { get; set; }
        public WatheqResponseDto WatheqDetail { get; set; }
    }
}
