using MediatR;
using CREDIT.Core.UnitOfWork;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core.Entities.AccountCreation;
using CREDIT.Core.Entities.Users;
using CREDIT.Integration.Core.Dto.Integeration.Nafath;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
using System.Collections.Generic;
using System;
using CREDIT.Core.Global;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Core.Helpers;
using CREDIT.Integration.Application.Services.Nafath.Queries.SendRequest;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.AccountCreation.Output;

namespace CREDIT.PropertyLoan.Application.Services.AccountCreation.Commands.SubmitAccountCreation
{
    public class SubmitAccountCreationCommandHandler : IRequestHandler<SubmitAccountCreationCommand, SubmitAccountCreationOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly IYakeenService _yakeenService;
        private readonly IDakhleeService _dakhleeService;
        private readonly IUtilities _utilities;
        private readonly Auth.Core.UnitOfWork.IUnitOfWork _authUnitofwork;
        private readonly Integration.Core.UnitOfWork.IUnitOfWork _intgUnitofwork;
        private readonly IMediator _mediator;
        public SubmitAccountCreationCommandHandler(IUnitOfWork unitOfWork,
            GlobalInfo globalInfo,
            IYakeenService yakeenService,
            IDakhleeService dakhleeService,
            IUtilities utilities,
            Auth.Core.UnitOfWork.IUnitOfWork authUnitofwork,
            Integration.Core.UnitOfWork.IUnitOfWork intgUnitofwork,
            IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _yakeenService = yakeenService;
            _dakhleeService = dakhleeService;
            _utilities = utilities;
            _authUnitofwork = authUnitofwork;
            _intgUnitofwork = intgUnitofwork;
            _mediator = mediator;
        }
        public async Task<SubmitAccountCreationOutputDto> Handle(SubmitAccountCreationCommand request, CancellationToken token)
        {
            var output = new SubmitAccountCreationOutputDto();
            User user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
            if (user != null)
            {
                var nafathClient = await _intgUnitofwork.NafathRequest.GetNafathRequestByRequestId(request.input.RequestId, token);
                if (nafathClient != null)
                {
                    var accountCreationDTO = new AccountCreationDTO();

                    var yakeenReqModl = YakeenInfoRequestModel.Create(
                               BirthDate: request.input.ClientDateOfBirth,
                               ClientId: request.input.ClientID,
                               Channel: GlobalInfo.Channel,
                               UserId: _globalInfo.UserId,
                               UserName: _globalInfo.UserName
                           );

                    var yakeenClientOutput = await _yakeenService.SaudiOrNonSaudiByNin(request.input.ClientID, request.input.ClientDateOfBirth, token);
                    if (yakeenClientOutput.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
                    {
                        throw new Auth.Core.Global.AppException(Auth.Core.Enum.AuthExceptionEnum.YakeenClientNotFound);
                    }
                    var BasicClientInfo = yakeenClientOutput?.Result?.personBasicInfo;
                    var yakeenAddresssOutput = await _yakeenService.SaudiOrNonSaudiAddressByNin(request.input.ClientID, request.input.ClientDateOfBirth, token);
                    if (yakeenAddresssOutput.ErrorCode != BaseOutput<PersonNationalAddressInfoOutPutDTO>.ErrorCodes.Success)
                    {
                        throw new Auth.Core.Global.AppException(Auth.Core.Enum.AuthExceptionEnum.YakeenAddressNotFound);
                    }
                    int? YakeenAddressId = yakeenAddresssOutput?.Result?.personNationalAddressInfo?.Addresses[0]?.Id;
                    var clientaddress = await _intgUnitofwork.YakeenAddress.GetByIdAsync(YakeenAddressId.Value, token);
                    user.YakeenClientId = yakeenClientOutput.Result?.personIdInfo?.Id;
                    accountCreationDTO.Allowances = request.input.Allowances;
                    accountCreationDTO.BaiscMonthlySalary = request.input.BaiscMonthlySalary;
                    accountCreationDTO.JobSectorCode = request.input.JobSectorCode;
                    accountCreationDTO.Allowances = request.input.Allowances;
                    accountCreationDTO.ReferenceID =     request.input.ReferenceID;
                    accountCreationDTO.ClientID = request.input.ClientID;
                    accountCreationDTO.ClientDateOfBirth = request.input.ClientDateOfBirth;
                    accountCreationDTO.ClientFullNameEn = request.input.ClientFullNameEn != null ? request.input.ClientFullNameEn : BasicClientInfo.firstNameT + BasicClientInfo.fatherNameT + BasicClientInfo.grandFatherNameT + BasicClientInfo.familyNameT;
                    accountCreationDTO.ClientFullNameAr = request.input.ClientFullNameAr != null ?request.input.ClientFullNameAr : BasicClientInfo.firstNameT + BasicClientInfo.fatherNameT + BasicClientInfo.grandFatherNameT + BasicClientInfo.familyNameT;
                    accountCreationDTO.MobileNumber = user.PhoneNumber.ToString();
                    accountCreationDTO.SocialStatusCode = BasicClientInfo.maritalStatusCode;
                    accountCreationDTO.GenderCode = BasicClientInfo.sexCode;
                    accountCreationDTO.ClientCityCode = clientaddress.CityCode;
                    accountCreationDTO.ClientBuildingNo = clientaddress.BuildingNumber.ToString();
                    accountCreationDTO.ClientZipCode = clientaddress.ZipCode.ToString();
                    accountCreationDTO.ClientAdditionalNumber = clientaddress.AdditionalNumber.ToString();
                    accountCreationDTO.ClientDistrict = clientaddress.District.ToString();
                    accountCreationDTO.ClientStreet = clientaddress.Street.ToString();
                    accountCreationDTO.PostCode = clientaddress.PostCode.ToString();
                    accountCreationDTO.City = clientaddress.City.ToString();
                    accountCreationDTO.Longitude = clientaddress.Longitude.ToString();
                    accountCreationDTO.Latitude = clientaddress.Latitude.ToString();
                    accountCreationDTO.BuildingNumber = clientaddress.BuildingNumber.ToString();
                    accountCreationDTO.District = clientaddress.District.ToString();
                    accountCreationDTO.District_L2 = clientaddress.District_L2.ToString();
                    accountCreationDTO.Street = clientaddress.Street.ToString();
                    accountCreationDTO.City_L2 = clientaddress.City_L2.ToString();
                    accountCreationDTO.UnitNumber = clientaddress.UnitNumber.ToString();
                    accountCreationDTO.Street_L2 = clientaddress.Street_L2.ToString();
                    var accountCreationRequest = Mapper.MapperObject.Mapper.Map<AccountCreationRequest>(accountCreationDTO);
                    await _unitOfWork.AccountCreationRequest.AddAsync(accountCreationRequest, token);
                    await _unitOfWork.CompleteAsync(token);
                    //ProviderIntegration
                    output.ReferenceID = accountCreationDTO.ReferenceID;
                    output.Errors = new List<Errors>();
                    output.StatusCode = 200;
                    var accountCreationResponse = Mapper.MapperObject.Mapper.Map<AccountCreationResponse>(output);
                    await _unitOfWork.AccountCreationResponse.AddAsync(accountCreationResponse, token);
                    await _unitOfWork.CompleteAsync(token);
                }
                else
                {
                    var nafathRequest = await _mediator.Send(new SendNafathRequestQuery(new SendNafathRequestModel { nationalId = request.input.ClientID }), token);
                    if (nafathRequest != null)
                    {
                        output.nafathRequestResponseModel.Random = nafathRequest.Result.Random;
                        output.nafathRequestResponseModel.TransId = nafathRequest.Result.TransId;
                    }
                }
            }      
            return output;
        }
    }
}
