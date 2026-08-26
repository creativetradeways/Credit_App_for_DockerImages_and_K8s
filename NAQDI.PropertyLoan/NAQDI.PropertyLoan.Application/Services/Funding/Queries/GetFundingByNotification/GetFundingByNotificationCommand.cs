using MediatR;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Core.Dto.Integraion.Funding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Notification.Output;

namespace CREDIT.PropertyLoan.Application.Services.Funding.Queries
{
    public record GetFundingByNotificationCommand(FundingResponseDto input, int ProductTypeId)
    : IRequest<NotificationOutputDto>
    {
    }
}
