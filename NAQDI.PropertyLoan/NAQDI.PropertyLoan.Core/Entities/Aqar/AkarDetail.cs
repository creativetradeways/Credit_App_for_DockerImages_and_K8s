using NAQDI.Core.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.Core.Entities.Aqar
{
    public class AqarDetail : AuditEntity
    {


        public int PropertyCode { get; set; }
        public List<ContentsOfProperty> ContentsOFProperty { set; get; }
        public List<AdditionalInformation> AdditionalInformation { set; get; }
        public List<FeaturesAndAmenities> FeaturesAndAmenities { set; get; }

        public List<FixturesAndFittings> FixturesandFittings { set; get; }
        public List<LocationAndNearby> LocationandNearby { set; get; }
        public string PropertyFile { get; set; }
        public string PropertyPicture { get; set; }


        [ForeignKey("AqarResponse")]
        public long AqarResponseId { set; get; }
        public AqarResponse AqarResponse { set; get; }
    }
}
