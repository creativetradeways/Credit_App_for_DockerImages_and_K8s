using MediatR;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services;
using CREDIT.Integration.Core.Dto.BlackList;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.PropertyLoan.Application.Services.Inquiry.Queries.GetInquiryDetails;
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
using CREDIT.PropertyLoan.Application.Services.Inquiry.Commands.SubmitInquiry;
using CREDIT.Core.Utilities;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Core.Services.UserEligibility;
using CREDIT.PropertyLoan.Application.Services.UseCases;
using CREDIT.Core.Helpers;
using CREDIT.Core.Dto.Integraion.Akar;
using CREDIT.Core.Entities.Property;
using System.Net;
using CREDIT.Core.Inegration.Akar;
using CREDIT.Core.Dto.Integraion;
using CREDIT.Core.Entities.Watheq;
using CREDIT.Infrastructure.Integration.Watheq;
using CREDIT.PropertyLoan.Application;
using CREDIT.PropertyLoan.Application.Services.Funding.Queries;
using System.Text.Json;
using CREDIT.Core.Dto.Integraion.Wathq;
using CREDIT.Infrastructure.File.UploadFileByte;
using CREDIT.Integration.Application.Services.BlackList.Queries.GetClientStatus;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Application.DTO.Dto.Funding.Input;

namespace CREDIT.PropertyLoan.Application.Services.Inquiry.Commands.InitInquiryCommand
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
        private readonly IAqarInegrationService _aqarInegrationService;
        private readonly IWatheqInegrationService _watheqInegrationService;

        private readonly IMediator _mediator;

        public SubmitInquiryCommandHandler(
            IUnitOfWork unitOfWork,
            GlobalInfo globalInfo,
            IYakeenService yakeenService,
            IUserEligibility userEligibility,
            AppSettingsConfiguration settings,
            IDakhleeService dakhleeService,
            IUtilities utilities,
            IAqarInegrationService aqarInegrationService,
            IWatheqInegrationService watheqInegrationService,
            IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _yakeenService = yakeenService;
            _userEligibility = userEligibility;
            _settings = settings;
            _dakhleeService = dakhleeService;
            _utilities = utilities;
            _aqarInegrationService = aqarInegrationService;
            _watheqInegrationService = watheqInegrationService;

            _mediator = mediator;
        }
        public async Task<SubmitInquiryOutputDto> Handle(SubmitInquiryCommand request, CancellationToken token)
        {
            Serilog.Log.Information("SubmitInquiryCommand request: " + JsonSerializer.Serialize(request));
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

            var yakeenClient = await _yakeenService.SaudiOrNonSaudiByNin(request.input.ClientId, request.input.ClientDateOfBirth, token);
            if (yakeenClient.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
            {
                throw new CREDIT.Auth.Core.Global.AppException(CREDIT.Auth.Core.Enum.AuthExceptionEnum.YakeenClientNotFound);
            }

            var date = DateUtilities.ParseCustomDateString(request.input.ClientDateOfBirth);
            if (date is null)
                throw new AppException(ExceptionEnum.BirthDateNotValid);

            var age = DateUtilities.CalculateAge(date.Value);

            _userEligibility.ValidateUserEligibilityForLoan(
                request.input.ClientId,
                request.input.BasicMonthlySalary,
                yakeenClient.Result.personIdInfo.idExpirationDate,
                yakeenClient.Result.personBasicInfo.firstNameT,
                age,
                _settings.QuotationEligibility,
                _settings.YakeenSettings);

            var dakhleeClient = new DakhleeClient();
            User user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
            if (user != null)
            {
                if (!(yakeenClient is null))
                    user.YakeenClientId = yakeenClient.Result.personIdInfo.Id;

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

            if (yakeenClient.Result.personIdInfo.idExpirationDate.Length > 10)
            {
                yakeenClient.Result.personIdInfo.idExpirationDate = yakeenClient.Result.personIdInfo.idExpirationDate.Substring(0, 10);
            }
            if (yakeenClient.Result.personIdInfo.idIssueDate.Length > 10)
            {
                yakeenClient.Result.personIdInfo.idIssueDate = yakeenClient.Result.personIdInfo.idIssueDate.Substring(0, 10);
            }


            Mapper.MapperObject.Mapper.Map(yakeenClient.Result.personBasicInfo, inquiry, typeof(personBasicInfo), typeof(InquiryRequest));
            Mapper.MapperObject.Mapper.Map(yakeenClient.Result.personIdInfo, inquiry, typeof(PersonIdInfo), typeof(InquiryRequest));

            inquiry.ClientIdTypeCode = request.input.ClientId.StartsWith("1") ? 1 : 2;
            //inquiry.SocialStatusCode = 1;
            inquiry.Id = 0;
            inquiry.UserId = _globalInfo.UserId;
            inquiry.CreateUser = _globalInfo.UserId;
            inquiry.ProductTypeId = Constants.ProductTypeId;
            inquiry.CreateDate = DateTime.Now;
            inquiry.ExternalId = _utilities.GetNewReferenceId();
            inquiry.BlackListServiceRequestId = blackListServiceRequestId;
            inquiry.JobSectorCode = request.input.JobSectorCode;
            inquiry.BasicMonthlySalary = request.input.BasicMonthlySalary;
            inquiry.YakeenId = yakeenClient.Result.YakeenClientId;
            
            inquiry.ClientDateOfBirth = request.input.ClientDateOfBirth;

            await _unitOfWork.InquiryRequest.AddAsync(inquiry, token);
            await _unitOfWork.CompleteAsync(token);

            if (request.input.SourceOfProperty == SourceOfPropertyEnum.Client)
            {
                //todo: validate saqNo is not null, and this validation should occur at the begining of this method
                //todo: no relation or link between table WatheqDetails & inquiryRequest, it should be one watheqDetail to many inquiryRequest
                //call watheq to validate saq , taqeem       
                output.IsPropertyData = false;
                var saqDetails = _unitOfWork.WatheqDetail.Find(x => x.SaqNo == request.input.SAQNo && x.OwnerNationalId == request.input.OwnerNationalId, token).FirstOrDefault();
                //if (saqDetails == null)
                saqDetails = await CreateWatheqDetail(request.input, token);
                output.WatheqDetail = Mapper.MapperObject.Mapper.Map<WatheqResponseDto>(saqDetails);

            }
            else if (request.input.SourceOfProperty == SourceOfPropertyEnum.NQDIMarketPlace)
            {
                AqarRequestDTO aqarRequestDto = CreateAqarRequestDto(request.input);
                CREDIT.Core.Entities.Property.AqarRequest aqarRequest = await CreateAqarRequest(inquiry, aqarRequestDto, token);

                var aqarProviders = await _unitOfWork.AqarProvider.GetAllAsync(token);
                List<CREDIT.Core.Entities.Property.AqarDetail> AqarDetails = new List<CREDIT.Core.Entities.Property.AqarDetail>();
                foreach (var provider in aqarProviders)
                {
                    var aqarResponseDTO = _aqarInegrationService.GetAqarInformationService(aqarRequestDto, provider, inquiry.ExternalId, _globalInfo.UserId, GlobalInfo.Channel, token);
                    if (aqarResponseDTO.ErrorCode != Core.Dto.Integraion.ServiceDto<AqarInfoResponseDTO>.ErrorCodes.Success)
                    {
                        continue;
                    }
                    else
                    {
                        var AqarResponse = Mapper.MapperObject.Mapper.Map<CREDIT.Core.Entities.Property.AqarResponse>(aqarResponseDTO.Output);
                        AqarResponse.AqarRequestId = aqarRequest.Id;
                        AqarResponse.CreateDate = DateTime.Now;
                        AqarResponse.CreateUser = _globalInfo.UserId;
                        AqarResponse.CreateUserName = _globalInfo.UserName;
                        AqarResponse.ProviderId = provider.Id;

                        FillAqarDetailWithData(AqarResponse, token);

                        await _unitOfWork.AqarResponse.AddAsync(AqarResponse, token);
                        await _unitOfWork.CompleteAsync(token);
                        AqarDetails.AddRange(await _unitOfWork.AqarDetail.GetAqarDetailsListById(AqarResponse.AqarDetails.Select(x => x.Id), token));
                    }
                }
                output.AqarDetails = Mapper.MapperObject.Mapper.Map<List<AqarDetailsOutputDto>>(AqarDetails);
                output.IsPropertyData = true;
            }

            output.ExternalId = inquiry.ExternalId;
            output.IsInitial = true;// dakhleeClient?.Id > 0 ? false : true;
            output.SourceOfProperty = request.input.SourceOfProperty;
            return output;
        }

        private void FillAqarDetailWithData(CREDIT.Core.Entities.Property.AqarResponse AqarResponse, CancellationToken token)
        {
            foreach (var v in AqarResponse.AqarDetails)
            {
                v.CreateDate = DateTime.Now;
                v.CreateUser = _globalInfo.UserId;
                v.CreateUserName = _globalInfo.UserName;
                foreach (var item in v.FeaturesAndAmenities)
                {
                    item.CreateDate = DateTime.Now;
                    item.CreateUser = _globalInfo.UserId;
                    item.CreateUserName = _globalInfo.UserName;
                }
                foreach (var item in v.LocationandNearby)
                {
                    item.CreateDate = DateTime.Now;
                    item.CreateUser = _globalInfo.UserId;
                    item.CreateUserName = _globalInfo.UserName;
                    item.CityId = _unitOfWork.City.Find(x => x.Code.ToString() == item.PropertyCityCode, token).FirstOrDefault().Id;
                }
                foreach (var item in v.ContentsOFProperty)
                {
                    item.CreateDate = DateTime.Now;
                    item.CreateUser = _globalInfo.UserId;
                    item.CreateUserName = _globalInfo.UserName;
                }
                foreach (var item in v.AdditionalInformation)
                {
                    item.CreateDate = DateTime.Now;
                    item.CreateUser = _globalInfo.UserId;
                    item.CreateUserName = _globalInfo.UserName;
                    if (Int32.Parse(item.Age) >= 1 && Int32.Parse(item.Age) <= 10)
                        item.PropertyAgeId = 1;
                    else if (Int32.Parse(item.Age) >= 1 && Int32.Parse(item.Age) <= 20)
                        item.PropertyAgeId = 2;
                    else if (Int32.Parse(item.Age) > 20)
                        item.PropertyAgeId = 3;
                }
                foreach (var item in v.FixturesandFittings)
                {
                    item.CreateDate = DateTime.Now;
                    item.CreateUser = _globalInfo.UserId;
                    item.CreateUserName = _globalInfo.UserName;
                }
                if (!string.IsNullOrEmpty(v.PropertyFile))
                {
                    using (var webClient = new WebClient())
                    {
                        var file = webClient.DownloadData(v.PropertyFile);
                        v.PropertyFile = _mediator.Send(new UploadFileByteCommand(file, "PropertyFile_" + DateTime.Now.Ticks + ".png"), token).Result;
                    }
                }
                if (!string.IsNullOrEmpty(v.PropertyPicture))
                {
                    using (var webClient = new WebClient())
                    {
                        var file = webClient.DownloadData(v.PropertyPicture);
                        v.PropertyPicture = _mediator.Send(new UploadFileByteCommand(file, "PropertyPicture_" + DateTime.Now.Ticks + ".png"), token).Result;
                    }
                }

            }
        }

        private AqarRequestDTO CreateAqarRequestDto(SubmitInquiryInputDto input)
        {
            return new AqarRequestDTO
            {
                ReferenceId = _utilities.GetNewReferenceId(),
                PropertyTypeCode = input.PropertyTypeId.ToString(),
                PropertyCityId = input.PropertyCityId,
                FinancePeriod = input.FinancePeriod
            };
        }

        private async Task<AqarRequest> CreateAqarRequest(InquiryRequest inquiry, AqarRequestDTO aqarRequestDto, CancellationToken token)
        {
            //todo: no relation or link between table AqarRequest & inquiryRequest, it will be one inquiry to many aqarRequest.
            var aqarRequest = Mapper.MapperObject.Mapper.Map<AqarRequest>(aqarRequestDto);
            aqarRequest.ExternalId = inquiry.ExternalId;
            aqarRequest.ClientId = inquiry.ClientId;
            aqarRequest.CreateDate = DateTime.Now;
            aqarRequest.CreateUser = inquiry.CreateUser;
            aqarRequest.CreateUserName = inquiry.CreateUserName;
            aqarRequest.InquiryRequestId = inquiry.Id;

            await _unitOfWork.AqarRequest.AddAsync(aqarRequest, token);
            await _unitOfWork.CompleteAsync(token);
            return aqarRequest;
        }

        private async Task<WatheqDetail> CreateWatheqDetail(SubmitInquiryInputDto input, CancellationToken token)
        {
            WatheqDetail saqDetails;
            ServiceDto<WatheqResponseDto> response = _watheqInegrationService.CheckSaqStatus(new Core.Dto.Integraion.Wathq.WatheqRequestDto
            {
                SaqNo = input.SAQNo,
                OwnerNationalId = input.OwnerNationalId,
            },
            _globalInfo.UserId,
            GlobalInfo.Lang, token);

            if (response.ErrorCode != ServiceDto<Core.Dto.Integraion.Wathq.WatheqResponseDto>.ErrorCodes.Success)
                throw new AppException(ExceptionEnum.WatheqResponseNotFound);

            if (response.Output != null && response.Output.DeedStatus.ToLower() != "active")
                throw new AppException(ExceptionEnum.WatheqResponseNotFound);

            saqDetails = Mapper.MapperObject.Mapper.Map<WatheqDetail>(response.Output);
            saqDetails.SaqNo = input.SAQNo;
            saqDetails.OwnerNationalId = input.OwnerNationalId;
            saqDetails.CreateDate = DateTime.Now;
            saqDetails.CreateUser = _globalInfo.UserId;

            await _unitOfWork.WatheqDetail.AddAsync(saqDetails, token);
            await _unitOfWork.CompleteAsync(token);
            return saqDetails;
        }

    }
}
