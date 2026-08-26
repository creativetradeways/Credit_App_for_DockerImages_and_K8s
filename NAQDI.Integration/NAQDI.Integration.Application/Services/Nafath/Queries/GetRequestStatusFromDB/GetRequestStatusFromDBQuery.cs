using MediatR;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Nafath;
using CREDIT.Integration.Core.Dto.Nafath.Input;
using CREDIT.Integration.Core.Dto.Nafath.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace CREDIT.Integration.Application.Services.Nafath.Queries.RetriveRequestStatus
{
    public record GetRequestStatusFromDBQuery(NafathRequestInput request) : IRequest<BaseOutput<RetriveRequestStatusResponseModel>>
    {
    }
}
