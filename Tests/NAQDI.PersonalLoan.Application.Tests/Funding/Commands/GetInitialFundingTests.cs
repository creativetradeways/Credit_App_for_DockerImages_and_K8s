using MediatR;
using Moq;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;
using CREDIT.PersonalLoan.Application.Services.Funding.Commands.GetFunding;
using CREDIT.PersonalLoan.Application.Tests.Mock;
using CREDIT.PersonalLoan.Application.Tests.MockIntegrationUnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Integration.Application.Services.Interfaces;

namespace CREDIT.PersonalLoan.Application.Tests.Funding.Commands
{
    public class GetInitialFundingTests
    {
        private Mock<IUnitOfWork> _unitOfWork;
        private Mock<CREDIT.Integration.Core.UnitOfWork.IUnitOfWork> _integrationUnitOfWork;
        private Mock<GlobalInfo> _globalInfo;
        private readonly Mock<IYakeenService> _yakeenService;
        private readonly Mock<IFundingProviderFactory> _fundingProviderFactory;
        private readonly Mock<IUtilities> _utilities;
        private readonly Mock<IDakhleeService> _dakhleeService;
        private readonly Mock<IMediator> _mediator;
        private readonly Mock<ISimahService> _simahService;

        GetInitialFundingCommandHandler _handler;
        public GetInitialFundingTests()
        {
            // Arrange
            _globalInfo = new Mock<GlobalInfo>();

            _globalInfo.Setup(g => g.UserId).Returns("1");
            _globalInfo.Setup(g => g.UserName).Returns("userName");
            _globalInfo.Setup(g => g.SetValues("en", "1"));

            _unitOfWork = MockUnitOfWorkWrapper.GetMock();
            _integrationUnitOfWork = MockIntegrationUOWWrapper.GetMock();
            _yakeenService = new Mock<IYakeenService>();
            _fundingProviderFactory = new Mock<IFundingProviderFactory>();
            _utilities = new Mock<IUtilities>();
            _dakhleeService = new Mock<IDakhleeService>();
            _mediator = new Mock<IMediator>();
            _simahService = new Mock<ISimahService>();

            _handler = new GetInitialFundingCommandHandler(
                _unitOfWork.Object,
                _yakeenService.Object,
                _fundingProviderFactory.Object,
                _utilities.Object,
                _globalInfo.Object,
                _dakhleeService.Object,
                _mediator.Object,
                _simahService.Object);
        }

        [Fact]
        public async Task InquiryRequestNotFound_ThrowsAppException()
        {
            // Arrange
            var command = new GetInitialFundingCommand(new GetInitialFundingInputDto { ClientId = "123", ExternalId = "NotFound", ProviderId = 1 });

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task ProviderNotFound_ThrowsAppException()
        {
            // Arrange
            var command = new GetInitialFundingCommand(new GetInitialFundingInputDto { ClientId = "123", ExternalId = "123", ProviderId = -1 });

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task FundingProviderIsNull_ThrowsAppException()
        {
            // Arrange
            var command = new GetInitialFundingCommand(new GetInitialFundingInputDto { ClientId = "123", ExternalId = "123", ProviderId = 1 });
            _fundingProviderFactory.Setup(f => f.Create(It.IsAny<Provider>())).Returns((IFundingProvider?)null);

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task FundingRequestIsNullAndSaved_ThrowsAppException()
        {
            // Arrange
            var command = new GetInitialFundingCommand(new GetInitialFundingInputDto { ClientId = "123", ExternalId = "123", ProviderId = 1 });
            _fundingProviderFactory.Setup(f => f.Create(It.IsAny<Provider>())).Returns(new Mock<IFundingProvider>().Object);
            _utilities.Setup(u => u.GetNewReferenceId()).Returns("TestReferenceId");
            
            _unitOfWork.Setup(m => m.FundingRequest.GetFirstOrDefault(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), CancellationToken.None)).
            ReturnsAsync((FundingRequest?)null);

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task GetInitialFundingFailure_ReturnsFailureStatus()
        {
            // Arrange
            var command = new GetInitialFundingCommand(new GetInitialFundingInputDto { ClientId = "123", ExternalId = "123", ProviderId = 1 });
            _fundingProviderFactory.Setup(f => f.Create(It.IsAny<Provider>())).Returns(new Mock<IFundingProvider>().Object);
            _utilities.Setup(u => u.GetNewReferenceId()).Returns("TestReferenceId");

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("TestReferenceId", result.ReferenceId);
            Assert.Equal(StatusCodeEnum.Failure, result.StatusCode);
        }

        [Fact]
        public async Task GetInitialFundingSuccess_ReturnsSuccessStatus()
        {
            // Arrange
            var command = new GetInitialFundingCommand(new GetInitialFundingInputDto { ClientId = "123", ExternalId = "123", ProviderId = 1 });
            var fundingProviderMock = new Mock<IFundingProvider>();

            _fundingProviderFactory.Setup(f => f.Create(It.IsAny<Provider>())).Returns(fundingProviderMock.Object);
            _utilities.Setup(u => u.GetNewReferenceId()).Returns("TestReferenceId");
            
            var initialFundingResponseDto = new InitialFundingResponseDto { StatusCode = StatusCodeEnum.Success };

            fundingProviderMock.Setup(f => f.GetInitialFunding(
                It.IsAny<InitialFundingRequestDto>(), 
                It.IsAny<string>(), 
                It.IsAny<string>(), 
                It.IsAny<string>(), 
                It.IsAny<ProductTypeEnum>(), 
                It.IsAny<CancellationToken>()))
                               .Returns(initialFundingResponseDto);
            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("TestReferenceId", result.ReferenceId);
            Assert.Equal(StatusCodeEnum.Success, result.StatusCode);
            Assert.Equal(5000, result.MonthlyPayment);
        }

    }
}
