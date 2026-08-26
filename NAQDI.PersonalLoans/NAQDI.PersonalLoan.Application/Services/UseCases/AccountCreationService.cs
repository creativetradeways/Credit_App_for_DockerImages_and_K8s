using CREDIT.Core.Global;
using CREDIT.PersonalLoan.Application.Services.UseCases;
using CREDIT.Core.UnitOfWork;
using System.Threading.Tasks;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Entities.AccountCreation;
using System.Collections.Generic;
using System.Threading;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Nafath;
using System;
using MediatR;
using CREDIT.Integration.Application.Services.Nafath.Queries.SendRequest;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.AccountCreation.Input;
using CREDIT.Application.DTO.Dto.AccountCreation.Output;
using CREDIT.Core;
using Credit.Shared.Helpers;

namespace CREDIT.PersonalLoan.Application.Services.UseCases
{
    public class AccountCreationService : IAccountCreationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly IYakeenService _yakeenService;
        private readonly IDakhleeService _dakhleeService;
        private readonly IAuthUtilities _utilities;
        private readonly Auth.Core.UnitOfWork.IUnitOfWork _authUnitofwork;
        private readonly Integration.Core.UnitOfWork.IUnitOfWork _intgUnitofwork;
        private readonly IMediator _mediator ;
        private readonly AppSettingsConfiguration _settings;
        public AccountCreationService(IUnitOfWork unitOfWork,
            GlobalInfo globalInfo,
            IYakeenService yakeenService,
            IDakhleeService dakhleeService,
            IAuthUtilities utilities,
            Auth.Core.UnitOfWork.IUnitOfWork authUnitofwork,
            Integration.Core.UnitOfWork.IUnitOfWork intgUnitofwork,
            IMediator mediator,
            AppSettingsConfiguration settings)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _yakeenService = yakeenService;
            _dakhleeService = dakhleeService;
            _utilities = utilities;
            _authUnitofwork = authUnitofwork;
            _intgUnitofwork = intgUnitofwork;
            _mediator = mediator;
            _settings = settings;
        }
        public async Task<AccountCreationDTO> InitAccountCreation(InitAccountCreationInputDto input, CancellationToken token)
        {
            var output = new AccountCreationDTO();
            User user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
            if (user != null)
            {
                var dakhleeClientOutput = await _dakhleeService.GetDakhleeClientByNin(user.ClientId, token);
                if (!(dakhleeClientOutput == null))
                {
                    user.DakhleeClientId = (int)dakhleeClientOutput.Id;
                    if (dakhleeClientOutput.IsGoverment == true)
                    {
                        output.Allowances = Convert.ToDecimal(dakhleeClientOutput.TotalAllownces);
                        output.BaiscMonthlySalary = Convert.ToDecimal(dakhleeClientOutput.BasicSalary);
                        output.JobSectorCode = 1;
                    }
                    else
                    {
                        //output.Allowances = (dakhleeClientOutput.OtherAllowance.HasValue || dakhleeClientOutput.HousingAllowance.HasValue) ? (dakhleeClientOutput.OtherAllowance + dakhleeClientOutput.HousingAllowance) : null;
                        //output.BaiscMonthlySalary = dakhleeClientOutput.BasicWage.HasValue ? dakhleeClientOutput.BasicWage : null;
                        output.Allowances = (Convert.ToDecimal(dakhleeClientOutput.OtherAllowance)>0 || Convert.ToDecimal(dakhleeClientOutput.HousingAllowance)>0) ? (Convert.ToDecimal(dakhleeClientOutput.OtherAllowance) + Convert.ToDecimal(dakhleeClientOutput.HousingAllowance)) : null;
                        output.BaiscMonthlySalary = Convert.ToDecimal(dakhleeClientOutput.BasicWage)>0 ? Convert.ToDecimal(dakhleeClientOutput.BasicWage) : null;
                        output.JobSectorCode = 2;
                    }
                }
                output.ReferenceID = _utilities.GetNewReferenceId();
                output.ClientID = input.ClientId;
                output.ClientDateOfBirth = input.ClientDateOfBirth;
            }
            return output;
        }
        public async Task<SubmitAccountCreationOutputDto> SubmitAccountCreation(SubmitAccountCreationInputDto input, CancellationToken token)
        {
            var output = new SubmitAccountCreationOutputDto();
            User user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
            if (user != null)
            {
                var nafathClient = await _intgUnitofwork.NafathRequest.GetNafathRequestByRequestId(input.RequestId, token);
                if (nafathClient != null)
                {
                    var yakeenReqModl = YakeenInfoRequestModel.Create(
                         BirthDate: input.ClientDateOfBirth,
                         ClientId: input.ClientID,
                         Channel: GlobalInfo.Channel,
                         UserId: _globalInfo.UserId,
                         UserName: _globalInfo.UserName
                     );

                    var yakeenClientOutput = await _yakeenService.SaudiOrNonSaudiByNin(input.ClientID, input.ClientDateOfBirth, token);
                    if (yakeenClientOutput.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
                    {
                        throw new Auth.Core.Global.AppException(Auth.Core.Enum.AuthExceptionEnum.YakeenClientNotFound);
                    }
                    var BasicClientInfo = yakeenClientOutput?.Result?.personBasicInfo;
                    var yakeenAddresssOutput = await _yakeenService.SaudiOrNonSaudiAddressByNin(input.ClientID, input.ClientDateOfBirth, token);
                    if (yakeenAddresssOutput.ErrorCode != BaseOutput<PersonNationalAddressInfoOutPutDTO>.ErrorCodes.Success)
                    {
                        throw new Auth.Core.Global.AppException(Auth.Core.Enum.AuthExceptionEnum.YakeenAddressNotFound);
                    }
                    int? YakeenAddressId = yakeenAddresssOutput?.Result?.personNationalAddressInfo?.Addresses[0]?.Id;
                    var clientaddress = await _intgUnitofwork.YakeenAddress.GetByIdAsync(YakeenAddressId.Value, token);
                    user.YakeenClientId = yakeenClientOutput.Result?.personIdInfo?.Id;

                    var accountCreationRequest = AccountCreationRequest.Create(
                        input.Allowances,
                        input.BaiscMonthlySalary,
                        input.JobSectorCode,
                        input.ReferenceID,
                        input.ClientID,
                        input.ClientDateOfBirth,
                        input.ClientFullNameEn != null ? input.ClientFullNameEn : BasicClientInfo.firstNameT + BasicClientInfo.fatherNameT + BasicClientInfo.grandFatherNameT + BasicClientInfo.familyNameT,
                        input.ClientFullNameAr != null ? input.ClientFullNameAr : BasicClientInfo.firstNameT + BasicClientInfo.fatherNameT + BasicClientInfo.grandFatherNameT + BasicClientInfo.familyNameT,
                        user.PhoneNumber.ToString(),
                        Convert.ToInt32(BasicClientInfo.maritalStatusCode),
                        BasicClientInfo.sexCode,
                        clientaddress.CityCode,
                        clientaddress.BuildingNumber.ToString(),
                        clientaddress.ZipCode.ToString(),
                        clientaddress.AdditionalNumber.ToString(),
                        clientaddress.District.ToString(),
                        clientaddress.Street.ToString(),
                        clientaddress.PostCode.ToString(),
                        clientaddress.City.ToString(),
                        clientaddress.Longitude.ToString(),
                        clientaddress.Latitude.ToString(),
                        clientaddress.District_L2.ToString(),
                        clientaddress.Street.ToString(),
                        clientaddress.City_L2.ToString(),
                        clientaddress.UnitNumber.ToString(),
                        clientaddress.Street_L2.ToString()
                        );

                    await _unitOfWork.AccountCreationRequest.AddAsync(accountCreationRequest, token);
                    await _unitOfWork.CompleteAsync(token);
                    //ProviderIntegration
                    output = Mapper.MapperObject.Mapper.Map<SubmitAccountCreationOutputDto>(accountCreationRequest);

                    output.ReferenceID = accountCreationRequest.ReferenceID;
                    output.Errors = new List<Errors>();
                    output.StatusCode = 200;
                    var accountCreationResponse = Mapper.MapperObject.Mapper.Map<AccountCreationResponse>(output);
                    await _unitOfWork.AccountCreationResponse.AddAsync(accountCreationResponse, token);
                    await _unitOfWork.CompleteAsync(token);
                }
                else
                {
                    var nafathRequest = await _mediator.Send(new SendNafathRequestQuery(new SendNafathRequestModel { nationalId = input.ClientID }), token);
                    if (nafathRequest != null)
                    {
                        output.nafathRequestResponseModel.Random = nafathRequest.Result.Random;
                        output.nafathRequestResponseModel.TransId = nafathRequest.Result.TransId;
                    }
                }
            }
            return output;
        }
        public async Task<AccountActivationNotificationOutput> AccountActivationNotification(AccountActivationNotificationInputDto model, CancellationToken token)
        {
            var output = new AccountActivationNotificationOutput();
            var accountActivationNotificationRequest = Mapper.MapperObject.Mapper.Map<AccountActivationNotificationRequest>(model);
            await _unitOfWork.AccountActivationNotificationRequest.AddAsync(accountActivationNotificationRequest, token);
            await _unitOfWork.CompleteAsync(token);
            output.ReferenceID = model.ReferenceID;
            output.StatusCode = model.StatusCode;
            output.Errors = model.Errors;
            var accountActivationNotificationResponse = Mapper.MapperObject.Mapper.Map<AccountActivationNotificationResponse>(output);
            await _unitOfWork.AccountActivationNotificationResponse.AddAsync(accountActivationNotificationResponse, token);
            await _unitOfWork.CompleteAsync(token);
            return output;
        }
    }
}
