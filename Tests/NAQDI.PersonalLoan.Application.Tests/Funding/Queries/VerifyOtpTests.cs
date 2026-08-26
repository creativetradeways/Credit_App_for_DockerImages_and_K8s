using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Auth.Application.Services;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.PersonalLoan.Application.Services.Funding.Queries;
using CREDIT.PersonalLoan.Application.Tests.Mock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.PersonalLoan.Application.Tests.Funding.Queries
{
    public  class VerifyOtpTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWork;        
        private readonly Mock<GlobalInfo> _globalInfo;
        private readonly Mock<IAuthOtpService> _otpService;

        private readonly VerifyOtpCommandHandler _handler;

        public VerifyOtpTests()
        {
            _unitOfWork = MockUnitOfWorkWrapper.GetMock();
            _globalInfo = new Mock<GlobalInfo>();
            GlobalInfo.SetLang("en");
            _otpService = new Mock<IAuthOtpService>();

            _handler = new VerifyOtpCommandHandler(
                _unitOfWork.Object,
                _globalInfo.Object,
                _otpService.Object);
        }

        [Fact]
        public async Task UserNotFound_ThrowsAppException()
        {
            // Arrange
            var command = new VerifyOtpCommand(new VerifyOTPInputDto(), (int)ProductTypeEnum.PersonalLoan);
            _globalInfo.Setup(x => x.UserId).Returns("notFoundUser");

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task FundingResponseNotFound_ThrowsAppException()
        {
            // Arrange
            var command = new VerifyOtpCommand(new VerifyOTPInputDto {ReferenceId = "NotFound" }, (int)ProductTypeEnum.PersonalLoan);
            _globalInfo.Setup(x => x.UserId).Returns("123");

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task ValidRequest_ReturnOutput()
        {
            // Arrange
            var command = new VerifyOtpCommand(new VerifyOTPInputDto { ReferenceId = "123" }, (int)ProductTypeEnum.PersonalLoan);
            _globalInfo.Setup(x => x.UserId).Returns("123");
            _otpService.Setup(o => o.VerifyCreditUserOtpByRefId(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
              .ReturnsAsync(new Auth.Core.Entities.User.UserOTP { IsVerified = true});

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsVerified); 
        }
    }
}
