using MediatR;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Inquiry.Output;

namespace CREDIT.PropertyLoan.Application.Services.Inquiry.Queries.GetInquiryDetails
{
    public class GetInquiryDetailsHandler : IRequestHandler<GetInquiryDetailsQuery, InitInquiryOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetInquiryDetailsHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<InitInquiryOutputDto> Handle(GetInquiryDetailsQuery request, CancellationToken token)
        {
            var inquiryRequest = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.input.ExternalId, Constants.ProductTypeId, token);
            if (inquiryRequest == null)
                throw new AppException(ExceptionEnum.InquiryNotFound);
            return Mapper.MapperObject.Mapper.Map<InitInquiryOutputDto>(inquiryRequest);
        }
    }
}
