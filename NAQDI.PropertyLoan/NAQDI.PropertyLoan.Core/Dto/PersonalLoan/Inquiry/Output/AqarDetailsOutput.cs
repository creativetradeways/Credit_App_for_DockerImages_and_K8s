using System.Collections.Generic;

namespace NAQDI.Core.Dto.Inquiry.Output
{
    public class AqarDetailsOutput
    {
        public int PropertyCode { get; set; }
        public List<ContentsOfPropertyOutput> ContentsOFProperty { set; get; }
        public List<AdditionalInformationOutput> AdditionalInformation { set; get; }
        public List<FeaturesAndAmenitiesOutput> FeaturesAndAmenities { set; get; }
        public List<FixturesAndFittingOutput> FixturesandFittings { set; get; }
        public List<LocationAndNearbyOutput> LocationandNearby { set; get; }
        public string PropertyFile { get; set; }
        public string PropertyPicture { get; set; }


    }
}