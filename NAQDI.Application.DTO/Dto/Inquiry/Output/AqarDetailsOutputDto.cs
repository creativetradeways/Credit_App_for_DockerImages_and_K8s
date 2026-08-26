using System.Collections.Generic;

namespace CREDIT.Application.DTO.Dto.Inquiry.Output
{
    public class AqarDetailsOutputDto
    {
        public int Id { get; set; }
        public int PropertyCode { get; set; }
        public List<ContentsOfPropertyOutputDto> ContentsOFProperty { set; get; }
        public List<AdditionalInformationOutputDto> AdditionalInformation { set; get; }
        public List<FeaturesAndAmenitiesOutputDto> FeaturesAndAmenities { set; get; }
        public List<FixturesAndFittingOutputDto> FixturesandFittings { set; get; }
        public List<LocationAndNearbyOutputDto> LocationandNearby { set; get; }
        public string PropertyFile { get; set; }
        public string PropertyPicture { get; set; }


    }
}