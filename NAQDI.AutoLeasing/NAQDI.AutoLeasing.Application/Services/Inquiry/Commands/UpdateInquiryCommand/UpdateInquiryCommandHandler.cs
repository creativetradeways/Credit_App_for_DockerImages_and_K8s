using MediatR;
using System.Threading.Tasks;
using System.Threading;
using CREDIT.Core.UnitOfWork;
using CREDIT.Core.Global;
using CREDIT.Core.Enum;

namespace CREDIT.AutoLeasing.Application.Services.Inquiry.Commands.UpdateInquiry
{
    public class UpdateInquiryCommandHandler : IRequestHandler<UpdateInquiryCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;

        public UpdateInquiryCommandHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
        }

        public async Task<bool> Handle(UpdateInquiryCommand request, CancellationToken token)
        {
            var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.input.ExternalId, request.input.ClientId, Constants.ProductTypeId, token);
            if (inquiry == null)
                throw new AppException(ExceptionEnum.InquiryNotFound);
            if(request.input.LoanAmount>0)
            inquiry.LoanAmount = request.input.LoanAmount;
            await _unitOfWork.InquiryRequest.UpdateAsync(inquiry,token);
            await _unitOfWork.CompleteAsync(token);
            return true;
        }

    }
}
