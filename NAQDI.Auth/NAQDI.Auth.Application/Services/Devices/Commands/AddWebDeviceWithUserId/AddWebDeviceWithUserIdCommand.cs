using MediatR;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Dto.Complains.Input;
using CREDIT.Auth.Core.Dto.Complains.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.Devices.Commands
{
    public record AddWebDeviceWithUserIdCommand(string deviceId, string userAgent, string userId) : IRequest<bool>
    {
    }
}
