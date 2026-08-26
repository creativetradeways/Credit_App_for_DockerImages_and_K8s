using Microsoft.AspNetCore.Components.Forms;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Core;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Services.UserEligibility;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.PersonalLoan.Application.Services.Funding.Queries;
using CREDIT.PersonalLoan.Application.Tests.Mock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.PersonalLoan.Application.Tests.Funding.Queries
{
    public class CanGetFundingTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWork;
        private readonly Mock<AppSettingsConfiguration> _settings;
        private readonly Mock<GlobalInfo> _globalInfo;

        private readonly CanGetFundingCommandHandler _handler;
        public CanGetFundingTests()
        {
            _unitOfWork = MockUnitOfWorkWrapper.GetMock();
            _settings = new Mock<AppSettingsConfiguration>();
            _globalInfo = new Mock<GlobalInfo>();

            _settings.Setup(s => s.Settings.CanGetFunding).Returns(48);
            GlobalInfo.SetLang("en");

            _handler = new CanGetFundingCommandHandler(
                _unitOfWork.Object,
                _settings.Object);
        }

        [Fact]
        public async Task HasActiveFundings_ReturnsCannotGetFunding()
        {
            // Arrange
            var request = new CanGetFundingCommand( new CanGetFundingInputDto { ClientId = "valid-client-id", ProductId = (int)ProductTypeEnum.PersonalLoan });
            
            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.False(result.CanGetFunding);
            Assert.Equal(CanGetFundingEnum.HasActiveProducts, result.ResultCode);
            Assert.Equal(48, result.RemainingHoursToGetFunding);
            Assert.Equal("PersonalLoan", result.productName);
        }

        [Fact]
        public async Task NoActiveFundingsAndInquiryIsNull_ReturnsCanGetFunding()
        {
            // Arrange
            var request = new CanGetFundingCommand(new CanGetFundingInputDto { ClientId = "valid-client-id", ProductId = (int)ProductTypeEnum.PersonalLoan });

            _unitOfWork.Setup(u => u.ApprovementQueue.GetActiveFundings(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
               .ReturnsAsync(new List<ApprovementQueue>());

            _unitOfWork.Setup(u => u.InquiryRequest.GetInquiryRequestByProductID(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                           .ReturnsAsync((InquiryRequest?)null);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.True(result.CanGetFunding);
            Assert.Equal(CanGetFundingEnum.Success, result.ResultCode);
        }

        [Fact]
        public async Task HasActiveQuotations_ReturnsCanGetFundingWithQuotations()
        {
            // Arrange
            var request = new CanGetFundingCommand(new CanGetFundingInputDto { ClientId = "valid-client-id", ProductId = (int)ProductTypeEnum.PersonalLoan });
            var inquiry = new InquiryRequest { Id = 1 };

            _unitOfWork.Setup(u => u.ApprovementQueue.GetActiveFundings(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
               .ReturnsAsync(new List<ApprovementQueue>());
            _unitOfWork.Setup(u => u.InquiryRequest.GetInquiryRequestByProductID(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                           .ReturnsAsync(inquiry);
            _unitOfWork.Setup(u => u.FundingResponse.GetLastActiveQuotationsByInquiryId(1, It.IsAny<CancellationToken>()))
                           .ReturnsAsync(new List<FundingResponse> { new FundingResponse() });

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.True(result.CanGetFunding);
            Assert.Equal(CanGetFundingEnum.HasActiveQuotations, result.ResultCode);
            Assert.True(result.HasActiveQuotations);
            Assert.NotEmpty(result.ActiveQuotations);
        }

        [Fact]
        public async Task NoActiveFundingsOrQuotations_ReturnsCanGetFunding()
        {
            // Arrange
            var request = new CanGetFundingCommand(new CanGetFundingInputDto { ClientId = "valid-client-id", ProductId = (int)ProductTypeEnum.PersonalLoan });
            var inquiry = new InquiryRequest { Id = 1 };

            _unitOfWork.Setup(u => u.ApprovementQueue.GetActiveFundings(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
                           .ReturnsAsync(new List<ApprovementQueue>());
            _unitOfWork.Setup(u => u.InquiryRequest.GetInquiryRequestByProductID(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                           .ReturnsAsync(inquiry);
            _unitOfWork.Setup(u => u.FundingResponse.GetLastActiveQuotationsByInquiryId(1, It.IsAny<CancellationToken>()))
                           .ReturnsAsync(new List<FundingResponse>());

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.True(result.CanGetFunding);
            Assert.Equal(CanGetFundingEnum.Success, result.ResultCode);
            Assert.False(result.HasActiveQuotations);
            Assert.Empty(result.ActiveQuotations);
        }
    }


}
