using MediatR;
using CREDIT.Auth.Application.Services.UseCases.DTO;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Auth.Core.Dto.Complains.Input;
using CREDIT.Auth.Core.Dto.Complains.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.Devices.Queries
{
    public record GetUserDevicesWithUserIdQuery(string userId) : IRequest<List<DeviceDTO>>
    {
    }
}
