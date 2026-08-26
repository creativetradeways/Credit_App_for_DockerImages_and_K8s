using MediatR;
using CREDIT.Application.DTO.Dto.Providers.Output;
using CREDIT.Core.Dto.Integraion.Sayarah;
using System.Collections.Generic;

namespace CREDIT.AutoLeasing.Application.Services.SayarahInegration.Commands.AmountTransferNotification
{

    public record AmountTransferNotificationCommand( ) : IRequest 
    {
    }
}
