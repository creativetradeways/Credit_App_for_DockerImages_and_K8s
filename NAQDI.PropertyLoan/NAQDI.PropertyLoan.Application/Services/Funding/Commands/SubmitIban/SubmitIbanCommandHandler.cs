using MediatR;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Simah.InPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using CREDIT.PropertyLoan.Application.Services.UseCases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.Funding.Output;

namespace CREDIT.PropertyLoan.Application.Services.Funding.Commands.CheckoutFunding
{
    public class SubmitIbanCommandHandler : IRequestHandler<SubmitIbanCommand, SubmitIBANOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IYakeenService _yakeenService;
        private readonly GlobalInfo _globalInfo;
        private readonly IUtilities _utilities;


        public SubmitIbanCommandHandler(
            IUnitOfWork unitOfWork,
            IYakeenService yakeenService,
            GlobalInfo globalInfo,
            IUtilities utilities)
        {
            _unitOfWork = unitOfWork;
            _yakeenService = yakeenService;
            _globalInfo = globalInfo;
            _utilities = utilities;
        }
        public async Task<SubmitIBANOutputDto> Handle(SubmitIbanCommand request, CancellationToken token)
        {
            var output = new SubmitIBANOutputDto();
            var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
            if (user == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(request.input.ReferenceId, Constants.ProductTypeId, token);
            if (fundingResponse == null)
                throw new AppException(ExceptionEnum.ItemNotFound);

            var provider = await _unitOfWork.Provider.GetById(request.input.ProviderId, token);
            if (provider == null)
                throw new AppException(ExceptionEnum.ProviderNotFound);

            //if (!_utilities.ValidateIban(request.input.Iban))
            //    throw new AppException(ExceptionEnum.IbanNotValid);

            //var userIban = await _unitOfWork.UserIban.GetUserIban(request.input.ExternalId, provider.Id, token);
            //if (userIban != null)
            //{
            //    Mapper.MapperObject.Mapper.Map(userIban, request.input);
            //}
            //else
            //{
            //    userIban = Mapper.MapperObject.Mapper.Map<FundingIban>(request.input);
            //    await _unitOfWork.UserIban.AddAsync(userIban, token);
            //}
            //await _unitOfWork.CompleteAsync(token);

            output.IsSubmitted = true;
            return output;
        }

       

    }
}
