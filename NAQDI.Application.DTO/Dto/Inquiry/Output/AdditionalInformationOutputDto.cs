namespace CREDIT.Application.DTO.Dto.Inquiry.Output
{
    public class AdditionalInformationOutputDto
    {
        public string PropertyType { get; set; }
        public bool Electricity { get; set; }
        public string Facade { get; set; }
        public bool Water { get; set; }
        public int PropertyLength { get; set; }
        public int PropertyWidth { get; set; }
        public int TotalFloors { get; set; }
        public bool Furniture { get; set; }
        public int NumberofParkings { get; set; }
        public int Apartments { get; set; }
        public string Age { get; set; }
    }
}