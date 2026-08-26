using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using MediatR;

namespace CREDIT.Auth.Application.Admin.AdminServices.Authenticate.Commands.BeginAdminRegister
{
	public record BeginAdminRegisterCommand(BeginAdminRegisterInput request) : IRequest<BeginAdminRegisterOutput>
	{
	}
}
