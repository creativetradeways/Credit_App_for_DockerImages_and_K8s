using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using MediatR;

namespace CREDIT.Auth.Application.Dashboard.Services.UserServices.Commands.EndActivateDashoardUser
{
	public record EndActivateCommand(EndActivateDashboardAccountInput request) : 
		IRequest<EndActivateDashboardAccountOutput>
	{
	}
}
