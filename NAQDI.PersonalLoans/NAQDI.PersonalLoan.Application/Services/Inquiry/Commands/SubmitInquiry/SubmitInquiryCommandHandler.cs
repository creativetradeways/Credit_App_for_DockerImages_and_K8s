using MediatR;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services;
using CREDIT.Integration.Core.Dto.BlackList;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.PersonalLoan.Application.Services.Inquiry.Queries.GetInquiryDetails;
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
using CREDIT.PersonalLoan.Application.Services.Inquiry.Commands.SubmitInquiry;
using CREDIT.Core.Utilities;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Core.Services.UserEligibility;
using CREDIT.PersonalLoan.Application.Services.UseCases;
using CREDIT.Core.Helpers;
using CREDIT.PersonalLoan.Application.Services.Funding.Queries;
using CREDIT.Integration.Application.Services.BlackList.Queries.GetClientStatus;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Application.DTO.Dto.Funding.Input;

namespace CREDIT.PersonalLoan.Application.Services.Inquiry.Commands.InitInquiryCommand
{
    
    public class SubmitInquiryCommandHandler : IRequestHandler<SubmitInquiryCommand, SubmitInquiryOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly IYakeenService _yakeenService;
        private readonly IUserEligibility _userEligibility; 
        private readonly AppSettingsConfiguration _settings;
        private readonly IDakhleeService _dakhleeService;
        private readonly IUtilities _utilities;
        private readonly IMediator _mediator;

        public SubmitInquiryCommandHandler(
            IUnitOfWork unitOfWork,
            GlobalInfo globalInfo,
            IYakeenService yakeenService,
            IUserEligibility userEligibility, 
            AppSettingsConfiguration settings,
            IDakhleeService dakhleeService,
            IUtilities utilities,
            IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _yakeenService = yakeenService;
            _userEligibility = userEligibility; 
            _settings = settings;
            _dakhleeService = dakhleeService;
            _utilities = utilities;
            _mediator = mediator;
        }
        public async Task<SubmitInquiryOutputDto> Handle(SubmitInquiryCommand request, CancellationToken token)
        {
            if (!request.input.Disclaimer)
                throw new AppException(ExceptionEnum.DisclaimerError);
            
            long? blackListServiceRequestId = (long?)null;

            if (request.input.SecondaryIncomeTypeId < 0)
                request.input.SecondaryIncomeTypeId = null;

            var clientStatus = await _mediator.Send(new BlackListQuery(request.input.ClientId, GlobalInfo.Channel, GlobalInfo.Lang), token);
            if (clientStatus.ErrorCode == BaseOutput<GetClientStatusOutput>.ErrorCodes.Success)
            {
                blackListServiceRequestId = clientStatus.Result.BlackListServiceRequestId;
                if (clientStatus.Result.Blocked)
                    throw new AppException(ExceptionEnum.UserBlackListed);
            }

            var output = new SubmitInquiryOutputDto();
            CanGetFundingInputDto model = new CanGetFundingInputDto() { ClientId = request.input.ClientId, ProductId = Constants.ProductTypeId };
            var canGetFunding = await _mediator.Send( new CanGetFundingCommand(model), token);
            if (!canGetFunding.CanGetFunding)
            {
                output.Status = canGetFunding.CanGetFunding;
                output.Remaining = canGetFunding.RemainingHoursToGetFunding;
                return output;
            }

            var yakeenClientOutput = await _yakeenService.SaudiOrNonSaudiByNin(request.input.ClientId, request.input.ClientDateOfBirth, token);
            if (yakeenClientOutput.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
                throw new CREDIT.Auth.Core.Global.AppException(CREDIT.Auth.Core.Enum.AuthExceptionEnum.YakeenClientNotFound);

            var date = DateUtilities.ParseCustomDateString(request.input.ClientDateOfBirth);
            if (date is null)
                throw new AppException(ExceptionEnum.BirthDateNotValid);

            var age = DateUtilities.CalculateAge(date.Value);

            _userEligibility.ValidateUserEligibilityForLoan(
                request.input.ClientId,
                request.input.BasicMonthlySalary,
                yakeenClientOutput.Result.personIdInfo.idExpirationDate,
                yakeenClientOutput.Result.personBasicInfo.firstNameT,
                age,
                _settings.QuotationEligibility,
                _settings.YakeenSettings);


            var inquiry = new InquiryRequest();
            Mapper.MapperObject.Mapper.Map(request.input, inquiry, typeof(SubmitInquiryInputDto), typeof(InquiryRequest));

            var dakhleeClient = new DakhleeClient();
            User user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
            if (user != null)
            {
                if (!(yakeenClientOutput is null))
                    user.YakeenClientId = yakeenClientOutput.Result.personIdInfo.Id;

                dakhleeClient = await _dakhleeService.GetDakhleeClientByNin(user.ClientId, token);
                if (!(dakhleeClient is null))
                    user.DakhleeClientId = (int)dakhleeClient?.Id;

                await _unitOfWork.CompleteAsync(token);
                //if (dakhleeClient != null)
                //{
                //    Mapper.MapperObject.Mapper.Map(dakhleeClient, inquiry, typeof(DakhleeClient), typeof(InquiryRequest));
                //}
            }


            if (yakeenClientOutput.Result.personIdInfo.idExpirationDate.Length > 10)
            {
                yakeenClientOutput.Result.personIdInfo.idExpirationDate = yakeenClientOutput.Result.personIdInfo.idExpirationDate.Substring(0, 10);
            }
            if (yakeenClientOutput.Result.personIdInfo.idIssueDate.Length > 10)
            {
                yakeenClientOutput.Result.personIdInfo.idIssueDate = yakeenClientOutput.Result.personIdInfo.idIssueDate.Substring(0, 10);
            }

            Mapper.MapperObject.Mapper.Map(yakeenClientOutput.Result.personBasicInfo, inquiry, typeof(personBasicInfo), typeof(InquiryRequest));
            Mapper.MapperObject.Mapper.Map(yakeenClientOutput.Result.personIdInfo, inquiry, typeof(PersonIdInfo), typeof(InquiryRequest));

            inquiry.ClientIdTypeCode = request.input.ClientId.StartsWith("1") ? 1 : 2;
            //inquiry.SocialStatusCode = 1;
            inquiry.Id = 0;
            inquiry.UserId = _globalInfo.UserId;
            inquiry.CreateUser = _globalInfo.UserId;
            inquiry.CreateDate = DateTime.Now;
            inquiry.ExternalId = _utilities.GetNewReferenceId();
            inquiry.JobSectorCode = request.input.JobSectorCode;
            inquiry.ProductTypeId = Constants.ProductTypeId;
            inquiry.BlackListServiceRequestId = blackListServiceRequestId;
            inquiry.BasicMonthlySalary = request.input.BasicMonthlySalary;
            inquiry.ClientIdExpiryDate = inquiry.ClientIdExpiryDate.Substring(0, 10);
            inquiry.YakeenId = yakeenClientOutput.Result.YakeenClientId;
            inquiry.ClientDateOfBirth = request.input.ClientDateOfBirth;

            await _unitOfWork.InquiryRequest.AddAsync(inquiry, token);
            await _unitOfWork.CompleteAsync(token);

            //if (dakhleeClient != null)
            //{
            //    var joinDate = _dakhleeService.JoinDateAccepted(dakhleeClient, token);
            //    if (!joinDate.accepted)
            //    {
            //        string msg = CREDIT.Core.Resources.ResourcesHepler.GetMessage(ExceptionEnum.JoinDateNotAccepted.ToString()).
            //            Replace("{0}", _globalInfo.UserName).
            //            Replace("{1}", joinDate.months.ToString());
            //        throw new AppException(msg);
            //    }
            //}

            output.ExternalId = inquiry.ExternalId;
            output.IsInitial = true;// dakhleeClient?.Id > 0 ? false : true;
            return output;
        }

      
    }
}
