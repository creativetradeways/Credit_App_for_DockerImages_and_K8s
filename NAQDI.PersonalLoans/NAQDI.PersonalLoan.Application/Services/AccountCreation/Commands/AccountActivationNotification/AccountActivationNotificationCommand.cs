using MediatR;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.AccountCreation.Input;
using CREDIT.Application.DTO.Dto.AccountCreation.Output;

namespace CREDIT.PersonalLoan.Application.Services.AccountCreation.Commands.AccountActivationNotification
{
    public record AccountActivationNotificationCommand(AccountActivationNotificationInputDto input): IRequest<AccountActivationNotificationOutput>
    {
    }
}
