using Credit.Shared.Helpers;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Core;
using CREDIT.Core.Dto.Integraion.Yakeen;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Dto.Integeration.Lean.Input;
using CREDIT.Integration.Infrastructure.Integration.Elm;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.PersonalLoan.Application.Services.Funding.Commands.CheckoutFunding
{
	public class SubmitIbanCommandHandler : IRequestHandler<SubmitIbanCommand, SubmitIBANOutputDto>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IYakeenClient _yakeenClient;
		private readonly GlobalInfo _globalInfo;
		private readonly IUtilities _utilities;
		private readonly ILeanService _leanService;
        private readonly AppSettingsConfiguration _setting;

        public SubmitIbanCommandHandler(
			IUnitOfWork unitOfWork,
            IYakeenClient yakeenClient,
			GlobalInfo globalInfo,
			IUtilities utilities,
			ILeanService leanService,
            AppSettingsConfiguration setting)
		{
			_unitOfWork = unitOfWork;
            _yakeenClient = yakeenClient;
			_globalInfo = globalInfo;
			_utilities = utilities;
			_leanService = leanService;
			_setting = setting;
        }
		public async Task<SubmitIBANOutputDto> Handle(SubmitIbanCommand request, CancellationToken token)
		{
			var output = new SubmitIBANOutputDto();
			var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
			if (user == null)
				throw new AppException(ExceptionEnum.RecordNotExist);

			//hardcoded for Mobile Application testing//
			if(user.ClientId == "2130635150" || user.ClientId == "2592431460")
				return new SubmitIBANOutputDto { IsSubmitted = true };


            if (_setting.Environment == "testing")
                return new SubmitIBANOutputDto { IsSubmitted = true };

            var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(request.input.ReferenceId, Constants.ProductTypeId, token);
			if (fundingResponse == null)
				throw new AppException(ExceptionEnum.ItemNotFound);

			var provider = await _unitOfWork.Provider.GetById(request.input.ProviderId, token);
			if (provider == null)
				throw new AppException(ExceptionEnum.ProviderNotFound);

			if (!_utilities.ValidateIban(request.input.Iban))
				throw new AppException(ExceptionEnum.IbanNotValid);

			var ibanVerificationRequest = new LeanIbanVerificationRequest
			{
				Iban = request.input.Iban,
				Identifications = new List<LeanIdentification>{ new LeanIdentification{ Type = "national_id", Value = user.ClientId}}
			}; 
            var ibanVerificationResult = await _yakeenClient.YakeenIBANVerificationAsync(token, user.ClientId, request.input.Iban, "CREDIT", GlobalInfo.Lang);
             
            if (ibanVerificationResult.errorDetails.errorCode == YakeenErrorCodes.InvalidFormateIban)
                throw new AppException(ExceptionEnum.InvalidFormateIban);

            if (ibanVerificationResult.errorDetails.errorCode == YakeenErrorCodes.YakeenIbanServiceDown
                || ibanVerificationResult.errorDetails.errorCode == YakeenErrorCodes.BankValidationFailed)
                throw new AppException(ExceptionEnum.YakeenIbanServiceDown);

            if (ibanVerificationResult.errorDetails.errorCode == YakeenErrorCodes.TooManyRequests)
                throw new AppException(ExceptionEnum.TooManyRequests);
			 
            if (!ibanVerificationResult.ResultItem)
                throw new AppException("IBAN ownership could not be verified by Yakeen");
			 
            ibanVerificationRequest.BankCode = GetBankCode(request.input.Iban);
			 

			var userIban = await _unitOfWork.UserIban.GetUserIban(request.input.ExternalId, provider.Id, token);
			if (userIban != null)
			{
				Mapper.MapperObject.Mapper.Map(userIban, request.input);
			}
			else
			{
				userIban = Mapper.MapperObject.Mapper.Map<FundingIban>(request.input);
				userIban.Iban = AESEncryption.Encrypt(userIban.Iban, _setting.Settings.SecurityManager);
				await _unitOfWork.UserIban.AddAsync(userIban, token);
			}
			await _unitOfWork.CompleteAsync(token);

			output.IsSubmitted = true;
			return output;
		}
        private string GetBankCode(string iban)
        {
            if (string.IsNullOrWhiteSpace(iban) || iban.Length < 6)
                return null;

            var cleanedIban = iban.Replace(" ", "").ToUpper();
            if (cleanedIban.StartsWith("SA") && cleanedIban.Length >= 6)
            {
                return cleanedIban.Substring(4, 2);
            }
            return null;
        }
		 

    }
}
