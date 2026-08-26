namespace CREDIT.Application.DTO.Dto.Lookup.Output
{
    public class CityOutputDto : EntityDto
    { 
        public string EnglishRegion { get; set; }
        public string ArabicRegion { get; set; }
        public string Code { get; set; }
        public bool IsActive { get; set; }
    }
}
