using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Application.DTO.Dto.Providers.Output;
using CREDIT.Core.Dto.Funding.Output;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Enum;
using System;
using System.Collections.Generic;

namespace CREDIT.Application.DTO.Dto.Funding.Output
{
    public class GetAllFinalFundingOutputDto
    {
        public string referenceId { get; set; }
        public StatusCodeEnum statusCode { get; set; }
        public string quotationNo { get; set; }
        public DateTime quotationExpiryDate { get; set; }
        public decimal maxLimitOfFinancing { set; get; }
        public decimal adminFees { set; get; }
        public DateTime loanStartDate { set; get; }
        public DateTime loanEndDate { set; get; }
        public decimal annualInterest { set; get; }
        public decimal flatRate { get; set; }
        public decimal amountFinancing { get; set; }
        public decimal totalAmountFinancing { set; get; }
        public decimal monthlyPayment { get; set; }
        public decimal profitRate { get; set; }
        public int financePeriod { get; set; }
        public bool interestRateType { set; get; }
        public string key { set; get; }
        public bool thereIsAccount { set; get; }
        public bool salaryAccount { set; get; }
        public bool requierdOpenAccount { set; get; }

        #region Crd
        public string creditCardName { set; get; }
        public string creditCardDescription { set; get; }
        public string creditCardFeatures { set; get; }
        public int creditCardsProductTypeId { set; get; }
        public DateTime firstPayment { get; set; }
        public ICollection<FundingFeesOutputDto> creditCardFees { set; get; }
        public List<AttachmentDto> attachmentfromfinanceprovider { get; set; }
        public List<AttachmentToUploadByClientOutPut> attachmentToUploadByClient { get; set; }
        #endregion
         
        public decimal downPayments { set; get; }
        public decimal finalPayments { set; get; }  
        public VehicleDetailOutputDto vehicleDetail { set; get; }

        public long providerId { get; set; }
        public GetProviderListOutputSmallDto provider { get; set; }
        public bool finalEqualInitial { get; set; }// Indicates if the final request is equal to the initial request
        public bool isInitialOffer { get; set; }

        public decimal? TotalFees { set; get; }
        public decimal? ProfitAmount { get; set; }
        public decimal? RepaymentAmount { get; set; }
        public int? OfferValidity { set; get; }
    }
}
