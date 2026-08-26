using MediatR;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services;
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
using CREDIT.AutoLeasing.Application.Services.Funding.Queries;
using CREDIT.Infrastructure.File.UploadFileByte;
using CREDIT.Integration.Core.Entities.Integeration.BlackList;
using CREDIT.Integration.Application.Services.BlackList.Queries.GetClientStatus;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Application.DTO.Dto.Funding.Input;

namespace CREDIT.AutoLeasing.Application.Services.Inquiry.Commands.InitInquiryCommand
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
        private readonly ISayarahInegrationService _sayarahInegrationService; 
        private readonly IMediator _mediator;


        public SubmitInquiryCommandHandler(
            IUnitOfWork unitOfWork,
            GlobalInfo globalInfo,
            IYakeenService yakeenService,
            IUserEligibility userEligibility,
            AppSettingsConfiguration settings,
            IDakhleeService dakhleeService,
            IUtilities utilities,
            ISayarahInegrationService sayarahInegrationService, 
            IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _yakeenService = yakeenService;
            _userEligibility = userEligibility;
            _settings = settings;
            _dakhleeService = dakhleeService;
            _utilities = utilities;
            _sayarahInegrationService = sayarahInegrationService; 
            _mediator = mediator;
        }
        public async Task<SubmitInquiryOutputDto> Handle(SubmitInquiryCommand request, CancellationToken token)
        {
            var output = new SubmitInquiryOutputDto();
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

            CanGetFundingInputDto model = new CanGetFundingInputDto() { ClientId = request.input.ClientId, ProductId = Constants.ProductTypeId };
            var canGetFunding = await _mediator.Send(new CanGetFundingCommand(model), token);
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

            DakhleeClient dakhleeClient = null;
            User user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
            if (user != null)
            {
                if (!(yakeenClientOutput is null))
                    user.YakeenClientId = yakeenClientOutput.Result.personIdInfo.Id;

                dakhleeClient = await _dakhleeService.GetDakhleeClientByNin(user.ClientId, token);
                if (!(dakhleeClient is null))
                    user.DakhleeClientId = (int)dakhleeClient?.Id;

                await _unitOfWork.CompleteAsync(token);
            }

            var inquiry = new InquiryRequest();
            Mapper.MapperObject.Mapper.Map(request.input, inquiry, typeof(SubmitInquiryInputDto), typeof(InquiryRequest));
            //if (dakhleeClient != null)
            //{
            //    Mapper.MapperObject.Mapper.Map(dakhleeClient, inquiry, typeof(DakhleeClient), typeof(InquiryRequest));
            //}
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
            inquiry.UserId = _globalInfo.UserId;
            inquiry.CreateUser = _globalInfo.UserId;
            inquiry.CreateDate = DateTime.Now;
            inquiry.ExternalId = _utilities.GetNewReferenceId();
            inquiry.ProductTypeId = Constants.ProductTypeId;
            inquiry.BasicMonthlySalary = request.input.BasicMonthlySalary;
            inquiry.ClientDateOfBirth = request.input.ClientDateOfBirth;
            output.IsSayarahData = false;

            var sayarahResponseDto = new ServiceDto<CarInformationResponseDto>();

            //todo: validate required input fields, and this validation should occur at the begining of this method

            if (string.IsNullOrEmpty(request.input.QuotationPdf))//todo: frontend should send QuotationMethod combobox value
            {
                CarInformationRequestDto sayarahRequestDto = CreateSayarahRequestDto(request.input);
                SayarahRequest sayarahRequest = await SaveSayarahRequest(inquiry, sayarahRequestDto, token);

                sayarahResponseDto = _sayarahInegrationService.GetCarInformationService(sayarahRequestDto, inquiry.ExternalId, _globalInfo.UserId, GlobalInfo.Channel, token);
                if (sayarahResponseDto.ErrorCode != ServiceDto<CarInformationResponseDto>.ErrorCodes.Success)
                    throw new AppException(ExceptionEnum.FailedToGetVehicleData);

                var sayarahResponse = Mapper.MapperObject.Mapper.Map<SayarahResponse>(sayarahResponseDto.Output);
                sayarahResponse.SayarahRequestId = sayarahRequest.Id;
                sayarahResponse.CreateDate = DateTime.Now;
                sayarahResponse.CreateUser = _globalInfo.UserId;
                sayarahResponse.CreateUserName = _globalInfo.UserName;
                SetExtraDataForVehicleDetails(sayarahResponse, token);

                await _unitOfWork.SayarahResponse.AddAsync(sayarahResponse, token);
                await _unitOfWork.CompleteAsync(token);

                List<VehicleDetail> VehicleDetails = _unitOfWork.VehicleDetail.Find(x => x.SayarahResponseId == sayarahResponse.Id, token, null, "VehicleMaker,VehicleModel,City,VehicleBodyType,VehicleColor,VehicleIdType").ToList();
                output.VehicleDetails = Mapper.MapperObject.Mapper.Map<List<VehicleDetailOutputDto>>(VehicleDetails);

                output.IsSayarahData = true;
            }

            inquiry.Id = 0;
            inquiry.BlackListServiceRequestId = blackListServiceRequestId;
            inquiry.YakeenId = yakeenClientOutput.Result.YakeenClientId;

            await _unitOfWork.InquiryRequest.AddAsync(inquiry, token);
            await _unitOfWork.CompleteAsync(token);

            if (!string.IsNullOrEmpty(request.input.DriverId))
            {
                var driver = new AdditionalDriver();
                driver.DateOfBirth = request.input.DriverDOB;
                driver.DriverId = request.input.DriverId;
                driver.PermissibleDrivingRatio = 1;
                driver.InquiryRequestId = inquiry.Id;
                driver.ExternalId = inquiry.ExternalId;
                driver.CreateDate = DateTime.Now;
                driver.CreateUser = _globalInfo.UserId;
                driver.CreateUserName = _globalInfo.UserName;
                await _unitOfWork.AdditionalDriver.AddAsync(driver, token);
                await _unitOfWork.CompleteAsync(token);
            }

            output.ExternalId = inquiry.ExternalId;
            output.IsInitial = true;// dakhleeClient != null ? false : true;
            return output;
        }

        private CarInformationRequestDto CreateSayarahRequestDto(SubmitInquiryInputDto input)
        {
            return new CarInformationRequestDto
            {
                ReferenceId = _utilities.GetNewReferenceId(),
                VehicleMakerCode = input.VehicleMakerId.ToString(),
                VehicleModelCode = input.VehicleModelId.ToString(),
                VehicleModelYear = input.VehicleModelYear.Value,
                NewVehicle = true
            };
        }

        private void SetExtraDataForVehicleDetails(SayarahResponse sayarahResponse, CancellationToken token)
        {
            foreach (var v in sayarahResponse.VehicleDetails)
            {
                v.VehicleIdTypeId = _unitOfWork.VehicleIdType.Find(x => x.Code == v.VehicleIdTypeCode, token).FirstOrDefault()?.Id;
                v.VehicleMakerId = _unitOfWork.VehicleMaker.Find(x => x.Code == v.VehicleMakerCode, token).FirstOrDefault()?.Id;
                v.VehicleModelId = _unitOfWork.VehicleModel.Find(x => x.Code == v.VehicleModelCode, token).FirstOrDefault()?.Id;
                v.VehicleMajorColorId = _unitOfWork.VehicleColor.Find(x => x.Code == v.VehicleMajorColorCode, token).FirstOrDefault()?.Id;
                v.VehicleFuel = v.VehicleFuel;

                v.CreateDate = DateTime.Now;
                v.CreateUser = _globalInfo.UserId;
                v.CreateUserName = _globalInfo.UserName;
                foreach (var s in v.VehicleSpecifications)
                {
                    s.CreateDate = DateTime.Now;
                    s.CreateUser = _globalInfo.UserId;
                    s.CreateUserName = _globalInfo.UserName;
                }
                if (!string.IsNullOrEmpty(v.VehiclePicture))
                {
                    using (var webClient = new WebClient())
                    {
                        var file = webClient.DownloadData(v.VehiclePicture);
                        v.VehiclePicture = _mediator.Send(new UploadFileByteCommand(file, "VehiclePicture_" + DateTime.Now.Ticks + ".png"), token).Result;
                    }
                }
                if (!string.IsNullOrEmpty(v.VehicleMakerLogo))
                {
                    using (var webClient = new WebClient())
                    {
                        var file = webClient.DownloadData(v.VehicleMakerLogo);
                        v.VehicleMakerLogo = _mediator.Send(new UploadFileByteCommand(file, "VehicleMakerLogo_" + DateTime.Now.Ticks + ".png"), token).Result;
                    }
                }
            }
        }

        private async Task<SayarahRequest> SaveSayarahRequest(InquiryRequest inquiry, CarInformationRequestDto sayarahRequestDto, CancellationToken token)
        {
            //todo: f.k relation required for SayarahRequest & inquiryRequest, it should be one SayarahRequest to many inquiryRequest

            var sayarahRequest = Mapper.MapperObject.Mapper.Map<SayarahRequest>(sayarahRequestDto);
            sayarahRequest.ExternalId = inquiry.ExternalId;
            sayarahRequest.ClientId = inquiry.ClientId;
            sayarahRequest.CreateDate = DateTime.Now;
            sayarahRequest.CreateUser = inquiry.CreateUser;
            sayarahRequest.CreateUserName = inquiry.CreateUserName;

            await _unitOfWork.SayarahRequest.AddAsync(sayarahRequest, token);
            await _unitOfWork.CompleteAsync(token);
            return sayarahRequest;
        }


    }
}
