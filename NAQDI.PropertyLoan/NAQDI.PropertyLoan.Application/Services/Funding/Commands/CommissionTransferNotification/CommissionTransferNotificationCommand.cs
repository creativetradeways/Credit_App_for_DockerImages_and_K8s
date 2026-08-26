using MediatR;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Notification.Input;
using CREDIT.Application.DTO.Dto.Notification.Output;

namespace CREDIT.PropertyLoan.Application.Services.Funding.Commands
{
    public record CommissionTransferNotificationCommand(CommissionTransferNotificationInputDto input)
    : IRequest<NotificationOutputDto>
    {
    }
}
