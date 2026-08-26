using NAQDI.AutoLeasing.Core.Entities.Base;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Lookup.Output
{
    public class GetJobSectorOutput : Entity
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsActive { get; set; }
    }

    public class GetFeesTypeOutput : Entity
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsActive { get; set; }
    }
}
