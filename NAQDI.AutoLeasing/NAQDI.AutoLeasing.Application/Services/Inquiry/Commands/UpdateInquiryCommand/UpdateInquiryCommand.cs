using MediatR;
using CREDIT.Application.DTO.Dto.Inquiry.Input;

namespace CREDIT.AutoLeasing.Application.Services.Inquiry.Commands.UpdateInquiry
{
    public record UpdateInquiryCommand(UpdateInquiryDto input) : IRequest<bool>

    {
    }
}
