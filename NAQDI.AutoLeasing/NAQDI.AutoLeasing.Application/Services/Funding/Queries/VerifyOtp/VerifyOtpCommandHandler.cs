using MediatR;
using CREDIT.Auth.Application.Services;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.AutoLeasing.Application.Services.UseCases;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Application.DTO.Dto.Funding.Output;

namespace CREDIT.AutoLeasing.Application.Services.Funding.Queries
{
    public class VerifyOtpCommandHandler : IRequestHandler<VerifyOtpCommand, VerifyOTPOutputDto >
    {
        private readonly IUnitOfWork _unitOfWork; 
        private readonly GlobalInfo _globalInfo;
        private readonly IAuthOtpService _oTpService;
        private readonly CREDIT.Auth.Core.UnitOfWork.IUnitOfWork _unitOfWorkAuth;

        public VerifyOtpCommandHandler(
            IUnitOfWork unitOfWork, 
            GlobalInfo globalInfo,
            IAuthOtpService  oTpService,
            Auth.Core.UnitOfWork.IUnitOfWork unitOfWorkAuth)
        {
            _unitOfWork = unitOfWork; 
            _globalInfo = globalInfo;
            _oTpService = oTpService;
            _unitOfWorkAuth = unitOfWorkAuth;
        }
        public async Task<VerifyOTPOutputDto > Handle(VerifyOtpCommand request, CancellationToken token)
        {
            var output = new VerifyOTPOutputDto();
            var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
            if (user == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(request.input.ReferenceId, request.ProductTypeId, token);
            if (fundingResponse == null)
                throw new AppException(ExceptionEnum.ItemNotFound);

            await _oTpService.VerifyCreditUserOtpByRefId(request.input.ReferenceId, request.input.Otp, token);
            await _unitOfWorkAuth.CompleteAsync(token);
            await _unitOfWork.CompleteAsync(token);
            output.IsVerified = true;
            return output;
        }
    }
}
