using CREDIT.Core.Global;
using CREDIT.PropertyLoan.Application.Services.UseCases;
using CREDIT.Core.UnitOfWork;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Entities.AccountCreation;
using System.Collections.Generic;
using System.Threading;

using CREDIT.Application.DTO.Dto.AccountCreation.Input;
using CREDIT.Application.DTO.Dto.AccountCreation.Output;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
using CREDIT.Integration.Core.Dto.Integeration.Nafath;
using MediatR;

namespace CREDIT.PropertyLoan.Application.Services.UseCases
{
	//public class AccountCreationService : IAccountCreationService
	//{
	//	private readonly IUnitOfWork _unitOfWork;
	//	private readonly GlobalInfo _globalInfo;
	//	private readonly IYakeenService _yakeenService;
	//	private readonly IDakhleeService _dakhleeService;
	//	private readonly IUtilities _utilities;
	//	private readonly Auth.Core.UnitOfWork.IUnitOfWork _authUnitofwork;
	//	private readonly Integration.Core.UnitOfWork.IUnitOfWork _intgUnitofwork;
 //       private readonly IMediator _mediator;
 //       public AccountCreationService(IUnitOfWork unitOfWork,
	//		GlobalInfo globalInfo,
	//		IYakeenService yakeenService,
	//		IDakhleeService dakhleeService,
	//		IUtilities utilities,
	//		Auth.Core.UnitOfWork.IUnitOfWork authUnitofwork,
 //           Integration.Core.UnitOfWork.IUnitOfWork intgUnitofwork,
 //           IMediator mediator)
 //       {
	//		_unitOfWork = unitOfWork;
	//		_globalInfo = globalInfo;
	//		_yakeenService = yakeenService;
	//		_dakhleeService = dakhleeService;
	//		_utilities = utilities;
	//		_authUnitofwork = authUnitofwork;
	//		_intgUnitofwork = intgUnitofwork;
 //           _mediator = mediator;
	//	}
	//	public async Task<AccountCreationDTO> InitAccountCreation(InitAccountCreationInputDto input , CancellationToken token)
	//	{
	//		var output = new AccountCreationDTO();
	//		User user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId,token );
	//		if (user != null)
	//		{
	//			var dakhleeClientOutput = await _dakhleeService.GetDakhleeClientByNin(user.ClientId,token);
	//			if (!(dakhleeClientOutput == null))
	//			{
	//				user.DakhleeClientId = (int)dakhleeClientOutput.Id;
	//				if (dakhleeClientOutput.IsGoverment == true)
	//				{
	//					output.Allowances = string.IsNullOrEmpty(dakhleeClientOutput.TotalAllownces) ? null : decimal.Parse(dakhleeClientOutput.TotalAllownces);
	//					output.BaiscMonthlySalary = string.IsNullOrEmpty(dakhleeClientOutput.BasicSalary) ? null : decimal.Parse(dakhleeClientOutput.BasicSalary);
	//					output.JobSectorCode = 1;
	//				}
	//				else
	//				{
	//					output.Allowances = (dakhleeClientOutput.OtherAllowance.HasValue || dakhleeClientOutput.HousingAllowance.HasValue) ? (dakhleeClientOutput.OtherAllowance + dakhleeClientOutput.HousingAllowance) : null;
	//					output.BaiscMonthlySalary = dakhleeClientOutput.BasicWage.HasValue ? dakhleeClientOutput.BasicWage : null;
	//					output.JobSectorCode = 2;
	//				}
	//			}
	//			output.ReferenceID = _utilities.GetNewReferenceId();
	//			output.ClientID = input.ClientId;
	//			output.ClientDateOfBirth = input.ClientDateOfBirth;
	//		}
	//		return output;
	//	}
	//	public async Task<SubmitAccountCreationOutputDto> SubmitAccountCreation(SubmitAccountCreationInputDto input, CancellationToken token)
	//	{
	//		var output = new SubmitAccountCreationOutputDto();
	//		User user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId,token);
	//		if (user != null)
	//		{
	//			var nafathClient = await _intgUnitofwork.NafathRequest.GetNafathRequestByRequestId(input.RequestId, token);
	//			if (nafathClient != null)
	//			{
	//				var accountCreationDTO = new AccountCreationDTO();

 //                   var yakeenReqModl = YakeenInfoRequestModel.Create(
 //                              BirthDate: input.ClientDateOfBirth,
 //                              ClientId: input.ClientID,
 //                              Channel: GlobalInfo.Channel,
 //                              UserId: _globalInfo.UserId,
 //                              UserName: _globalInfo.UserName
 //                          );
					 
	//				var yakeenClientOutput = await _yakeenService.SaudiOrNonSaudiByNin(input.ClientID, input.ClientDateOfBirth,token);
	//				if (yakeenClientOutput.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
	//				{
	//					throw new Auth.Core.Global.AppException(Auth.Core.Enum.ExceptionEnum.YakeenClientNotFound);
	//				}
	//				var BasicClientInfo = yakeenClientOutput?.Result?.personBasicInfo;
	//				var yakeenAddresssOutput = await _yakeenService.SaudiOrNonSaudiAddressByNin(input.ClientID, input.ClientDateOfBirth, token);
	//				if (yakeenAddresssOutput.ErrorCode != BaseOutput<PersonNationalAddressInfoOutPutDTO>.ErrorCodes.Success)
	//				{
	//					throw new Auth.Core.Global.AppException(Auth.Core.Enum.ExceptionEnum.YakeenAddressNotFound);
	//				}
	//				int? YakeenAddressId = yakeenAddresssOutput?.Result?.personNationalAddressInfo?.Addresses[0]?.Id;
	//				var clientaddress = await _intgUnitofwork.YakeenAddress.GetByIdAsync(YakeenAddressId.Value, token);
	//				user.YakeenClientId = yakeenClientOutput.Result?.personIdInfo?.Id;
	//				accountCreationDTO.Allowances = input.Allowances;
	//				accountCreationDTO.BaiscMonthlySalary = input.BaiscMonthlySalary;
	//				accountCreationDTO.JobSectorCode = input.JobSectorCode;
	//				accountCreationDTO.Allowances = input.Allowances;
	//				accountCreationDTO.ReferenceID = input.ReferenceID;
	//				accountCreationDTO.ClientID = input.ClientID;
	//				accountCreationDTO.ClientDateOfBirth = input.ClientDateOfBirth;
	//				accountCreationDTO.ClientFullNameEn = input.ClientFullNameEn != null ? input.ClientFullNameEn : BasicClientInfo.firstNameT+BasicClientInfo.fatherNameT+BasicClientInfo.grandFatherNameT+BasicClientInfo.familyNameT;
	//				accountCreationDTO.ClientFullNameAr = input.ClientFullNameAr != null ? input.ClientFullNameAr : BasicClientInfo.firstNameT+BasicClientInfo.fatherNameT+BasicClientInfo.grandFatherNameT+BasicClientInfo.familyNameT;
	//				accountCreationDTO.MobileNumber = user.PhoneNumber.ToString();
	//				accountCreationDTO.SocialStatusCode = BasicClientInfo.maritalStatusCode;
	//				accountCreationDTO.GenderCode = BasicClientInfo.sexCode;
	//				accountCreationDTO.ClientCityCode = clientaddress.CityCode;
	//				accountCreationDTO.ClientBuildingNo = clientaddress.BuildingNumber.ToString();
	//				accountCreationDTO.ClientZipCode = clientaddress.ZipCode.ToString();
	//				accountCreationDTO.ClientAdditionalNumber = clientaddress.AdditionalNumber.ToString();
	//				accountCreationDTO.ClientDistrict = clientaddress.District.ToString();
	//				accountCreationDTO.ClientStreet = clientaddress.Street.ToString();
	//				accountCreationDTO.PostCode = clientaddress.PostCode.ToString();
	//				accountCreationDTO.City = clientaddress.City.ToString();
	//				accountCreationDTO.Longitude = clientaddress.Longitude.ToString();
	//				accountCreationDTO.Latitude = clientaddress.Latitude.ToString();
	//				accountCreationDTO.BuildingNumber = clientaddress.BuildingNumber.ToString();
	//				accountCreationDTO.District = clientaddress.District.ToString();
	//				accountCreationDTO.District_L2 = clientaddress.District_L2.ToString();
	//				accountCreationDTO.Street = clientaddress.Street.ToString();
	//				accountCreationDTO.City_L2 = clientaddress.City_L2.ToString();
	//				accountCreationDTO.UnitNumber = clientaddress.UnitNumber.ToString();
	//				accountCreationDTO.Street_L2 = clientaddress.Street_L2.ToString();
	//				var accountCreationRequest = Mapper.MapperObject.Mapper.Map<AccountCreationRequest>(accountCreationDTO);
	//				await _unitOfWork.AccountCreationRequest.AddAsync(accountCreationRequest,token);
	//				await _unitOfWork.CompleteAsync(token);
	//				//ProviderIntegration
	//				output.ReferenceID = accountCreationDTO.ReferenceID;
	//				output.Errors = new List<Errors>();
	//				output.StatusCode = 200;
	//				var accountCreationResponse = Mapper.MapperObject.Mapper.Map<AccountCreationResponse>(output);
	//				await _unitOfWork.AccountCreationResponse.AddAsync(accountCreationResponse, token);
	//				await _unitOfWork.CompleteAsync(token);
	//			}
	//			else
	//			{
	//				var nafathRequest = await _mediator.Send(new SendRequestQuery(new SendRequestRequestModel { nationalId = input.ClientID }, GlobalInfo.Channel, _globalInfo.UserId),token);
	//				if (nafathRequest != null)
	//				{
	//					output.nafathRequestResponseModel.Random = nafathRequest.Result.Random;
	//					output.nafathRequestResponseModel.TransId = nafathRequest.Result.TransId;
	//				}
	//			}
	//		}
	//		return output;
	//	}
	//	public async Task<AccountActivationNotificationOutput> AccountActivationNotification(AccountActivationNotificationInputDto model, CancellationToken token)
	//	{
	//		var output = new AccountActivationNotificationOutput();
	//		var accountActivationNotificationRequest = Mapper.MapperObject.Mapper.Map<AccountActivationNotificationRequest>(model);
	//		await _unitOfWork.AccountActivationNotificationRequest.AddAsync(accountActivationNotificationRequest, token);
	//		await _unitOfWork.CompleteAsync(token);
	//		output.ReferenceID = model.ReferenceID;
	//		output.StatusCode = model.StatusCode;
	//		output.Errors = model.Errors;
	//		var accountActivationNotificationResponse = Mapper.MapperObject.Mapper.Map<AccountActivationNotificationResponse>(output);
	//		await _unitOfWork.AccountActivationNotificationResponse.AddAsync(accountActivationNotificationResponse, token);
	//		await _unitOfWork.CompleteAsync(token);
	//		return output;
	//	}
	//}
}
