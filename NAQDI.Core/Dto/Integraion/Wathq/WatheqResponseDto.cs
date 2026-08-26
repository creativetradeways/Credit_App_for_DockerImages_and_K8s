using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Dto.Integraion.Wathq
{
    public class WatheqResponseDto
    {
        public string DeedStatus { get; set; }
        public DeedDetailDto DeedDetails { set; get; }
        public CourtDetailDto CourtDetails { set; get; }
        public DeedInfoDto DeedInfo { set; get; }
        public List<OwnerDetailDto> OwnerDetails { set; get; }
        public DeedLimitsDetailDto DeedLimitsDetails { set; get; }
        public RealEstateDetailDto RealEstateDetails { set; get; }
    }
}
