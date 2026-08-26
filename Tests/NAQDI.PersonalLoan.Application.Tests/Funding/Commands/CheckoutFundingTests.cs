using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.PersonalLoan.Application.Services.Funding.Commands.CheckoutFunding;
using CREDIT.PersonalLoan.Application.Tests.Mock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.PersonalLoan.Application.Tests.Funding.Commands
{
    public class CheckoutFundingTests
    {
        private Mock<IUnitOfWork> _unitOfWork;
        private Mock<GlobalInfo> _globalInfo;
        private readonly Mock<IYakeenService> _yakeenService;

        private readonly CheckoutFundingCommandHandler _handler;

        public CheckoutFundingTests()
        {
            // Arrange
            _globalInfo = new Mock<GlobalInfo>();

            _globalInfo.Setup(g => g.UserId).Returns("1");
            _globalInfo.Setup(g => g.UserName).Returns("userName");
            _globalInfo.Setup(g => g.SetValues("en", "1"));

            _unitOfWork = MockUnitOfWorkWrapper.GetMock();
            _yakeenService = new Mock<IYakeenService>();

            _handler = new CheckoutFundingCommandHandler(
                _unitOfWork.Object,
                _yakeenService.Object,
                _globalInfo.Object);
        }

        [Fact]
        public async Task DisclaimerNotAccepted_ThrowsAppException()
        {
            // Arrange
            var command = new CheckoutFundingCommand(new CheckoutFundingInputDto {Disclaimer = false });

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task UserNotFound_ThrowsAppException()
        {
            // Arrange
            var command = new CheckoutFundingCommand(new CheckoutFundingInputDto { Disclaimer = true, ClientId = "notFoundUser" });

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task InquiryNotFound_ThrowsAppException()
        {
            // Arrange
            var command = new CheckoutFundingCommand(new CheckoutFundingInputDto { 
                Disclaimer = true, 
                ClientId = "123", 
                ExternalId = "notFoundId" });

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task FundingResponseNotFound_ThrowsAppException()
        {
            // Arrange
            var command = new CheckoutFundingCommand(new CheckoutFundingInputDto
            {
                Disclaimer = true,
                ClientId = "123",
                ExternalId = "123",
                ReferenceId = "NotFoundId"
            });

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task YakeenUserIsNull_ThrowsAppException()
        {
            // Arrange
            var command = new CheckoutFundingCommand(new CheckoutFundingInputDto
            {
                Disclaimer = true,
                ClientId = "123",
                ExternalId = "123",
                ReferenceId = "123"
            });
            _yakeenService.Setup(y => y.SaudiOrNonSaudiByNin(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync((BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>?)null);


            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task UserIbanIsNotNull_ThrowsAppException()
        {
            // Arrange
            var command = new CheckoutFundingCommand(new CheckoutFundingInputDto
            {
                Disclaimer = true,
                ClientId = "123",
                ExternalId = "123",
                ReferenceId = "123"
            });

            var yakeenUser = new BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>();
            yakeenUser.Result = new YakeenSaudiOrNonSauidiByNinOutPutDTO();
            yakeenUser.Result.personBasicInfo = new personBasicInfo { firstNameT = "a", fatherNameT = "b", grandFatherNameT = "c" };            
            _yakeenService.Setup(y => y.SaudiOrNonSaudiByNin(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(yakeenUser);


            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal("1", result.Iban);
            Assert.Equal("ProviderName", result.Key);
            Assert.Equal("a b c", result.FullName);
        }

    }
}
