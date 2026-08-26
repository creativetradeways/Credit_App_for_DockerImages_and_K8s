using MediatR;
using CREDIT.Core.UnitOfWork;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core.Entities.AccountCreation;
using CREDIT.Application.DTO.Dto.AccountCreation.Output;

namespace CREDIT.PropertyLoan.Application.Services.AccountCreation.Commands.AccountActivationNotification
{

    public class AccountActivationNotificationCommandHandler : IRequestHandler<AccountActivationNotificationCommand, AccountActivationNotificationOutput>
    {
        private readonly IUnitOfWork _unitOfWork;    
        public AccountActivationNotificationCommandHandler(
            IUnitOfWork unitOfWork )
        {
            _unitOfWork = unitOfWork;  
        }
        public async Task<AccountActivationNotificationOutput> Handle(AccountActivationNotificationCommand request, CancellationToken token)
        {

            var output = new AccountActivationNotificationOutput();
            var accountActivationNotificationRequest = Mapper.MapperObject.Mapper.Map<AccountActivationNotificationRequest>(request.input);
            await _unitOfWork.AccountActivationNotificationRequest.AddAsync(accountActivationNotificationRequest, token);
            await _unitOfWork.CompleteAsync(token);
            output.ReferenceID = request.input.ReferenceID;
            output.StatusCode = request.input.StatusCode;
            output.Errors = request.input.Errors;
            var accountActivationNotificationResponse = Mapper.MapperObject.Mapper.Map<AccountActivationNotificationResponse>(output);
            await _unitOfWork.AccountActivationNotificationResponse.AddAsync(accountActivationNotificationResponse, token);
            await _unitOfWork.CompleteAsync(token);
            return output;
        }
    }
}
