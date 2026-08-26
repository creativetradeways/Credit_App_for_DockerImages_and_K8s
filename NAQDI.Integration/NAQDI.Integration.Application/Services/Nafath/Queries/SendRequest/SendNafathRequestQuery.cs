using MediatR;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Nafath;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Application.Services.Nafath.Queries.SendRequest
{
    public record SendNafathRequestQuery(SendNafathRequestModel model)://, string channel, string userId) : 
        IRequest<BaseOutput<SendNafathResponseModel>>
    {
    }
}
