
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.AccountCreation.Input;
using CREDIT.Application.DTO.Dto.AccountCreation.Output;

namespace CREDIT.PersonalLoan.Application.Services.UseCases
{
    public interface IAccountCreationService
	{
		Task<AccountCreationDTO> InitAccountCreation(InitAccountCreationInputDto model, CancellationToken token);
        Task<SubmitAccountCreationOutputDto> SubmitAccountCreation(SubmitAccountCreationInputDto model, CancellationToken token);
		Task<AccountActivationNotificationOutput> AccountActivationNotification(AccountActivationNotificationInputDto model, CancellationToken token);

	}
}
