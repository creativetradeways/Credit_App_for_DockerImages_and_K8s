namespace CREDIT.Application.DTO.Dto.RacCriteria.Output
{
    public class DelinquencyRuleOutput
    {
        public string TimePeriod { get; set; }
        public string Bucket { get; set; }
        public int? MinOccurrences { get; set; }
    }
}
