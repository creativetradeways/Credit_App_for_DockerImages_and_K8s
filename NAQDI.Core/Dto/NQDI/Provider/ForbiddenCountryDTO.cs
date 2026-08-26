using CREDIT.Core.Entities.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Dto.NQDI.Provider
{
    public class ForbiddenCountryDTO
    {
        public int Id { get; set; }
        public int Code { set; get; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public string Nationalities { get; set; }
        public string iso_alpha2_code { get; set; }
        public bool IsForbidden { get; set; }
    }
}
