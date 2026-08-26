using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using MediatR;

namespace CREDIT.Auth.Application.Dashboard.Services.UserServices.Commands.BeginActivate
{
	public record BeginActivateCommand(BeginActivateDashboardAccountInput request) : IRequest<BeginActivateDashboardAccountOutput>
	{
	}
}
