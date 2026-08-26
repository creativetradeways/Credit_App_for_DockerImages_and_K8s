using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut
{
    public class PersonNationalAddressInfoOutPutDTO
    { 
    public PersonNationalAddressInfo personNationalAddressInfo { get; set; }
    }
    public class PersonNationalAddressInfo
    {
        public List<Address> Addresses { get; set; }
    }

    public class Address
    {
        public string BuildingNumber { get; set; }
        public string Street { get; set; }
        public string District { get; set; }
        public string City { get; set; }
        public string PostCode { get; set; }
        public string AdditionalNumber { get; set; }
        public string UnitNumber { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string City_L2 { get; set; }
        public string Street_L2 { get; set; }
        public string District_L2 { get; set; }
        public int Id { get; set; }
    }
}
