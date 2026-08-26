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

namespace CREDIT.PersonalLoan.Application.Services.AccountCreation.Commands.SubmitAccountCreation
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

                    var accountCreationRequest = AccountCreationRequest.Create(
                        request.input.Allowances,
                        request.input.BaiscMonthlySalary,
                        request.input.JobSectorCode,
                        request.input.ReferenceID,
                        request.input.ClientID,
                        request.input.ClientDateOfBirth,
                        request.input.ClientFullNameEn != null ? request.input.ClientFullNameEn : BasicClientInfo.firstNameT + BasicClientInfo.fatherNameT + BasicClientInfo.grandFatherNameT + BasicClientInfo.familyNameT,
                        request.input.ClientFullNameAr != null ? request.input.ClientFullNameAr : BasicClientInfo.firstNameT + BasicClientInfo.fatherNameT + BasicClientInfo.grandFatherNameT + BasicClientInfo.familyNameT,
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
