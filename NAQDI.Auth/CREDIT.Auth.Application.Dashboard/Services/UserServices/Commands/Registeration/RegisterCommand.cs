using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using MediatR;

namespace CREDIT.Auth.Application.Dashboard.Services.UserServices.Commands.Registeration
{
	public record RegisterCommand(BeginDashboardRegisterInput request) : IRequest<BeginDashboardRegisterOutput>
	{
	}
}
