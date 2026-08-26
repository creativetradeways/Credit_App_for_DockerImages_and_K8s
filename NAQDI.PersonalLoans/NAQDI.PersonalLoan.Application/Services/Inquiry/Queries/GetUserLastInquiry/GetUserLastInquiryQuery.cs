using CREDIT.Application.DTO.Dto.Inquiry.Input;
using MediatR;

namespace CREDIT.PersonalLoan.Application.Services.Inquiry.Queries.GetUserLastInquiry
{
    public record GetUserLastInquiryQuery(string clientId, int productId)
  : IRequest<SubmitInquiryInputDto>
    {
    }
}
