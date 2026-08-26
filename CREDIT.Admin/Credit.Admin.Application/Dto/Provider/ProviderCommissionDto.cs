using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Providers;
using NQDI.Admin.Application.Dto;
using System.ComponentModel.DataAnnotations.Schema;


namespace Credit.Admin.Application.Dto.Provider
{
    public class ProviderCommissionDto : EntityDto
    {
        public long ProviderId { get; set; }
        public int ProductId { get; set; }
        public decimal AmountFrom { get; set; }
        public decimal AmountTo { get; set; }
        public string IsActive { get; set; }
        public int CommissionTypeId { get; set; }
       
        public decimal Commission { get; set; }
    }
}
