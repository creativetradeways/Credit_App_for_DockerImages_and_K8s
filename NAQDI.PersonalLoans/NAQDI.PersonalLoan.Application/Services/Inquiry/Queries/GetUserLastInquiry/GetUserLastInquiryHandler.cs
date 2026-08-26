using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.PersonalLoan.Application.Services.Inquiry.Queries.GetUserLastInquiry
{
    
    public class GetUserLastInquiryHandler : IRequestHandler<GetUserLastInquiryQuery, SubmitInquiryInputDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetUserLastInquiryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SubmitInquiryInputDto> Handle(GetUserLastInquiryQuery request, CancellationToken token)
        {
            var lastinquiry = await _unitOfWork.InquiryRequest.GetLastInquiryForClient(request.clientId, request.productId, token);
            if (lastinquiry == null)
                throw new AppException(ExceptionEnum.InquiryNotFound);
            return Mapper.MapperObject.Mapper.Map<SubmitInquiryInputDto>(lastinquiry);
        }
    }
}
