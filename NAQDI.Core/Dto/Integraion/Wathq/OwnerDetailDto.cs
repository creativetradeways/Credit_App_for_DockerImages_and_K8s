namespace CREDIT.Core.Dto.Integraion.Wathq
{
    public class OwnerDetailDto
    {
        public string OwnerName { set; get; }
        public string BirthDate { set; get; }
        public string IdNumber { set; get; }
        public string IdType { set; get; }
        public string IdTypeText { set; get; }
        public string OwnerType { set; get; }
        public string Nationality { set; get; }
        public decimal OwningArea { set; get; }
        public int OwningAmount { set; get; }
        public int Constrained { set; get; }
        public int Halt { set; get; }
        public int Pawned { set; get; }
        public int Testament { set; get; }
    }
}
