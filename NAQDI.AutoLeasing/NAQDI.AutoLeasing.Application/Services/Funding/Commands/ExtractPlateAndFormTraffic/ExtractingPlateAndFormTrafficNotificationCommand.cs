using MediatR;
using CREDIT.Application.DTO.Dto.Notification.Input;
using CREDIT.Application.DTO.Dto.Notification.Output;
namespace CREDIT.AutoLeasing.Application.Services.Funding.Commands
{
    public record ExtractingPlateAndFormTrafficNotificationCommand(ExtractingPlateInputDto input) : 
        IRequest<NotificationOutputDto>
    {
    }
}
