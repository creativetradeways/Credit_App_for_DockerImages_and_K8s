using Microsoft.AspNetCore.Components.Forms;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.PersonalLoan.Application.Services.Inquiry.Queries.GetInquiryDetails;
using CREDIT.PersonalLoan.Application.Tests.Mock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.PersonalLoan.Application.Tests.Inquiry.Queries
{
    public class GetInquiryDetailsTests
    {
        private Mock<IUnitOfWork> _unitOfWork;
        private readonly GetInquiryDetailsHandler _handler;
        public GetInquiryDetailsTests()
        {
            _unitOfWork = MockUnitOfWorkWrapper.GetMock();
            _handler = new GetInquiryDetailsHandler(_unitOfWork.Object);
        }

        [Fact]
        public async Task InquiryRequestDoesNotExist_ThrowsAppException()
        {
            // Arrange
            var request = new GetInquiryDetailsQuery(new GetInquiryDetailsInputDto { ExternalId = "invalid-id" });
            _unitOfWork.Setup(u => u.InquiryRequest.GetFirstOrDefault("invalid-id", Constants.ProductTypeId, It.IsAny<CancellationToken>()))
                           .ReturnsAsync((InquiryRequest?)null);

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(request, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_InquiryRequestExists_ReturnsInitInquiryOutputDto()
        {
            // Arrange
            var request = new GetInquiryDetailsQuery (new GetInquiryDetailsInputDto { ExternalId = "123" });
            
            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(5000, result.BaiscMonthlySalary);
        }
    }
}
