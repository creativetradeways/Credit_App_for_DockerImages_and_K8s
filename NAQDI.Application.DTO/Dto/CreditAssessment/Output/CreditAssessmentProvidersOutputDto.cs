namespace CREDIT.Application.DTO.Dto.CreditAssessment.Output
{
    public class CreditAssessmentProvidersOutputDto  : EntityDto
    {
        public long ProviderId { get; set; }
        public bool IsEligible { get; set; }=true;

    }
}
