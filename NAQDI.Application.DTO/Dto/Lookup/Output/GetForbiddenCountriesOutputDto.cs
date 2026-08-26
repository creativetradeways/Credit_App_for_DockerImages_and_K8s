namespace CREDIT.Application.DTO.Dto.Lookup.Output
{
    public class GetForbiddenCountriesOutputDto : LookupOutputDto
    {
        public bool IsForbidden{ get; set; }
        public string iso_alpha2_code { get; set; }
        public string Nationalities { get; set; }       
                            
    }
     
}
