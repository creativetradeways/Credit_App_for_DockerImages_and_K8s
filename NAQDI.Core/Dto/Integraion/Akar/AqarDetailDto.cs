using CREDIT.Core.Dto.Integraion.Funding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Dto.Integraion.Akar
{
    public class AqarDetailDto
    {
        public int PropertyCode { get; set; }
        public List<ContentsOfPropertyDto> ContentsOFProperty { set; get; }
        public List<AdditionalInformationDto> AdditionalInformation { set; get; }
        public List<FeaturesAndAmenitiesDto> FeaturesAndAmenities { set; get; }
        public List<FixturesAndFittingsDto> FixturesandFittings { set; get; }
        public List<LocationAndNearbyDto> LocationandNearby { set; get; }
        public string PropertyFile { get; set; }
        public string PropertyPicture { get; set; }
    }
}
