using MediatR;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Dto.BlackList;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.AutoLeasing.Application.Services.Inquiry.Queries.GetInquiryDetails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core;
using CREDIT.Core.Enum;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.AutoLeasing.Application.Services.Inquiry.Commands.SubmitInquiry;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Core.Utilities;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Core.Services.UserEligibility;
using CREDIT.AutoLeasing.Application.Services.UseCases;
using CREDIT.Core.Helpers;
using CREDIT.Core.Dto.Integraion.Sayarah;
using CREDIT.Core.Dto.Integraion;
using CREDIT.Core.Entities.CREDIT.Vehicle;
using System.Net;
using CREDIT.Core.Inegration.Sayarah;
using CREDIT.Application.DTO.Dto.Inquiry.Output;

namespace CREDIT.AutoLeasing.Application.Services.Inquiry.Commands.InitInquiryCommand
{
    
    public class AddDriverCommandHandler : IRequestHandler<AddDriverCommand, AdditionalDriverOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;

        public AddDriverCommandHandler(
            IUnitOfWork unitOfWork,
            GlobalInfo globalInfo)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
        }
        public async Task<AdditionalDriverOutputDto> Handle(AddDriverCommand request, CancellationToken token)
        {
            try
            {
                var output = new AdditionalDriverOutputDto();
                var inquiryRequest = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.input.ExternalId, Constants.ProductTypeId, token);
                if (inquiryRequest == null)
                {
                    throw new AppException(ExceptionEnum.InquiryNotFound);
                }
                var driver = Mapper.MapperObject.Mapper.Map<AdditionalDriver>(request.input);
                driver.CreateDate = DateTime.Now;
                driver.CreateUser = _globalInfo.UserId;
                driver.CreateUserName = _globalInfo.UserName;
                driver.InquiryRequestId = inquiryRequest.Id;
                await _unitOfWork.AdditionalDriver.AddAsync(driver, token);
                await _unitOfWork.CompleteAsync(token);
                output.Added = true;
                return output;
            }
            catch (Exception ex)
            {

                throw;
            }
            
        }

    }
}
