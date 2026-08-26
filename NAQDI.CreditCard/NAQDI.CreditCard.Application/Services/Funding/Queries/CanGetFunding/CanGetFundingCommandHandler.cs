using MediatR;
using CREDIT.Core;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.CreditCard.Application.Services.UseCases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Funding.Output;

namespace CREDIT.CreditCard.Application.Services.Funding.Queries
{
    public class CanGetFundingCommandHandler : IRequestHandler<CanGetFundingCommand, CanGetFundingOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        
        private readonly AppSettingsConfiguration _settings;

        public CanGetFundingCommandHandler(
            IUnitOfWork unitOfWork, 
            AppSettingsConfiguration settings)
        {
            _unitOfWork = unitOfWork;
            
            _settings = settings;
        }
        public async Task<CanGetFundingOutputDto> Handle(CanGetFundingCommand request, CancellationToken token)
        {
            var output = new CanGetFundingOutputDto();
            //Check if the user has Active Product
            (bool hasActiveFundings, int remainingHours, string productName) ActiveProducts = await HasActiveFundings(request.input.ClientId, token);
            if (ActiveProducts.hasActiveFundings)
            {
                //Has Active Product
                output.CanGetFunding = false;
                output.RemainingHoursToGetFunding = ActiveProducts.remainingHours;
                output.productName = ActiveProducts.productName;
                output.ResultCode = CanGetFundingEnum.HasActiveProducts;
                return output;

            }
            else
            {

                var inquiry = await _unitOfWork.InquiryRequest.GetInquiryRequestByProductID(request.input.ProductId, request.input.ClientId, token);
                if (inquiry == null)
                {
                    output.CanGetFunding = true;
                    output.ResultCode = CanGetFundingEnum.Success;
                    return output;
                }
                else
                {


                    List<FundingResponse> fundingResponses = await _unitOfWork.FundingResponse.GetLastActiveQuotationsByInquiryId(inquiry.Id, token);
                    if (fundingResponses != null && fundingResponses.Count > 0)//Has Active Quotations
                    {
                        output.CanGetFunding = true;
                        output.ResultCode = CanGetFundingEnum.HasActiveQuotations;
                        output.HasActiveQuotations = true;
                        output.ActiveQuotations = CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map<List<CheckoutFundingOutputDto>>(fundingResponses);
                        return output;
                    }
                    else
                    {
                        output.CanGetFunding = true;
                        output.ResultCode = CanGetFundingEnum.Success;
                        return output;
                    }

                }
            }
        }

        private async Task<(bool hasActiveFundings, int remainingHours, string product)> HasActiveFundings(string clientId, CancellationToken token)
        {
            bool hasActiveFundings = true;
            int remainingHours = default(int);
            string productName = string.Empty;

            var logs = await _unitOfWork.ApprovementQueue.GetActiveFundings(clientId, _settings.Settings.CanGetFunding, token);
            if (logs.Count == 0)
                hasActiveFundings = false;
            else
            {
                var firstLog = logs.First();
                remainingHours = _settings.Settings.CanGetFunding - DateTime.Now.Subtract((DateTime)logs.First().CreateDate).Hours;
                productName = GlobalInfo.Lang == "ar" ? firstLog.ProductType.NameAr.ToString() : firstLog.ProductType.NameEn.ToString();
            }

            (bool hasActiveFundings, int remainingHours, string product) val = (hasActiveFundings, remainingHours, productName);
            return val;
        }
    }
}
