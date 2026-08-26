using CREDIT.Application.Contract.Enums;
using CREDIT.Application.Contract.Services.Interface;
using CREDIT.Core;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;

namespace CREDIT.Application.Contract.Services
{
    public class CommissionCalculator(IUnitOfWork unitOfWork, GlobalInfo globalInfo, AppSettingsConfiguration settings) : ICommissionCalculator
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly GlobalInfo _globalInfo = globalInfo;
        private readonly AppSettingsConfiguration _settings = settings;
        private const int VatPercentageDivider = 100;
        private const int CommissionRoundingDecimals = 3;
        private static readonly Dictionary<string, CommissionTypeEnum> _commissionTypeMap = new(StringComparer.OrdinalIgnoreCase)
                {
                    { "Fixed Amount", CommissionTypeEnum.FixedAmount },
                    { "Percentage", CommissionTypeEnum.Percentage }
                };
        public async Task<Invoice> CalculateCommission(FundingResponse userFunding, CancellationToken token, Invoice invoice)
        {
            Invoice result = new Invoice();
            var commissionTypesTask = await _unitOfWork.CommissionType.GetAllAsync(token);
            var providerCommissionTask = await _unitOfWork.ProviderCommission.GetByAmountRangeandProductTypeId(userFunding, token);

            List<CommissionType> commissionType = commissionTypesTask;
            ProviderCommission providerCommission = providerCommissionTask;

            CommissionType selectedCommissionType = commissionType.FirstOrDefault(item => item.Id == providerCommission.CommissionTypeId);

            if (_commissionTypeMap.TryGetValue(selectedCommissionType.NameEn, out var commissionTypeEnum))
            {
                result = commissionTypeEnum switch
                {
                    CommissionTypeEnum.FixedAmount => await DoFixedAmountCalculation(userFunding, providerCommission, token, invoice),
                    CommissionTypeEnum.Percentage => await DoPercenctageCalculation(userFunding, providerCommission, token, invoice),
                    _ => throw new InvalidOperationException($"Unknown commission type: {commissionTypeEnum}")
                };
            }
            result.ProductTypeId=userFunding.ProductTypeId;
            return result;
        }
        private Task<Invoice> DoFixedAmountCalculation(FundingResponse userFunding, ProviderCommission providerCommission, CancellationToken token, Invoice invoice)
        {
            decimal calculatedCommission = Math.Round(providerCommission.Commission * (1 + (_settings.Settings.VATRatio / VatPercentageDivider)), CommissionRoundingDecimals);
            invoice.CommissionFixedAmount = providerCommission.Commission;
            invoice.CommissionPercentage = 0;
            invoice.CommissionValueWithOutVAT = providerCommission.Commission;
            invoice.TotalCommissionValue = calculatedCommission;
            invoice.VatValue = Math.Round((providerCommission.Commission / VatPercentageDivider) * _settings.Settings.VATRatio, CommissionRoundingDecimals);
            invoice.CommissionPercentage = 0;
            invoice.VatRatio = _settings.Settings.VATRatio;
            invoice.IsPercenctage = false;
            return Task.FromResult(invoice);
        }
        private Task<Invoice> DoPercenctageCalculation(FundingResponse userFunding, ProviderCommission providerCommission, CancellationToken token, Invoice invoice)
        {
            decimal calculatedCommission = Math.Round(((providerCommission.Commission / VatPercentageDivider) * userFunding.TotalAmountFinancing) * (1 + (_settings.Settings.VATRatio) / VatPercentageDivider), CommissionRoundingDecimals);
            invoice.CommissionFixedAmount = 0;
            invoice.CommissionPercentage = providerCommission.Commission;
            invoice.CommissionValueWithOutVAT = ((providerCommission.Commission / VatPercentageDivider) * userFunding.TotalAmountFinancing);
            invoice.TotalCommissionValue = calculatedCommission;
            invoice.VatValue = Math.Round((((providerCommission.Commission / VatPercentageDivider) * userFunding.TotalAmountFinancing) / VatPercentageDivider) * _settings.Settings.VATRatio, CommissionRoundingDecimals);
            invoice.VatRatio = _settings.Settings.VATRatio;
            invoice.IsPercenctage = true;
            return Task.FromResult(invoice);
        }
    }
}
