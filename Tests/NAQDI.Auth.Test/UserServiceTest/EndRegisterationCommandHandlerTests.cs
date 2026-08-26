using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Moq;
using CREDIT.Auth.Application.Services;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core.Dto.Email.Input;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Test.Mock;
using CREDIT.Core.Enum;
using CREDIT.Integration.Application.Services;
using CREDIT.Integration.Core.Enum;
using CREDIT.Auth.Core.Helpers;

namespace CREDIT.Auth.Test.UserServiceTest
{

    public class EndRegisterationCommandHandlerTests
    {
        private readonly Mock<ApplicationUserManager> _userManagerMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IUserOTPRepository> _userOTPRepositoryMock;


        private readonly Mock<IAuthEmailNotification> _mailSenderMock;
        private readonly Mock<IAuthSmsNotification> _smsProviderMock;
        private readonly Mock<IAuthOtpService> _oTpServiceMock;
        private readonly Mock<IUserPasswordService> _userPasswordServiceMock;


        public EndRegisterationCommandHandlerTests()
        {

            var store = new Mock<IUserStore<ApplicationUser<string>>>();
            var options = new Mock<IOptions<IdentityOptions>>();

            _userManagerMock = new Mock<ApplicationUserManager>(store.Object , options.Object);
            _unitOfWorkMock = MockAuthUnitOfWorkWrapper.GetMock();

            _mailSenderMock = new Mock<IAuthEmailNotification>();
            _smsProviderMock = new Mock<IAuthSmsNotification>();
            _oTpServiceMock = new Mock<IAuthOtpService>();
            _userPasswordServiceMock = new Mock<IUserPasswordService>();
            _userOTPRepositoryMock = new Mock<IUserOTPRepository>();
        }

        //[Fact]
        //public async Task Handle_ValidRequest_ShouldReturnSuccess()
        //{
        //    // Arrange
        //    var request = new EndRegisterationCommand(new Core.Dto.Authentication.Input.EndRegisterInput
        //    {
        //        ClientId = "1234567890",
        //        Email = "test@example.com",
        //        PhoneNumber = "966557894561",
        //        Disclaimer = true,
        //        ClientDateOfBirth = "11-11-2000",
        //        Otp = "0000",
        //        Password = "password",
        //        ProductType = (int)ProductTypeEnum.PersonalLoan
        //    });

        //    var user = new ApplicationUser<string>
        //    {
        //        PhoneNumber = "0584561230",
        //        Email = "test@example.com",
        //        ClientId = "1234567890"
        //    };

        //    var userOtp = new UserOTP
        //    {
        //        IsVerified = true
        //    };

        //    var userManagerResult = IdentityResult.Success;

        //    _oTpServiceMock.Setup(s => s.VerifyOtp(It.IsAny<SMSMethodEnum>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
        //        .ReturnsAsync(userOtp);

        //    _userManagerMock.Setup(u => u.CreateAsync(It.IsAny<ApplicationUser<string>>(), It.IsAny<string>()))
        //        .ReturnsAsync(userManagerResult);

        //    _userPasswordServiceMock.Setup(u => u.AddUserPassword(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
        //        .Returns(Task.CompletedTask);

       

        //    _mailSenderMock.Setup(m => m.SendMailAsync(It.IsAny<SendEmailInputDto>(), It.IsAny<CancellationToken>()))
        //        .ReturnsAsync(true);

  

        //    var handler = new EndRegisterationCommandHandler(
        //     _userManagerMock.Object,
        //     _unitOfWorkMock.Object,
        //     _userOTPRepositoryMock.Object,
        //     _mailSenderMock.Object,
        //     _smsProviderMock.Object,
        //     _oTpServiceMock.Object,
        //     _userPasswordServiceMock.Object);

        //    // Act
        //    var result = await handler.Handle(request, CancellationToken.None);

        //    // Assert
        //    Assert.True(result.Succes);
        //    _oTpServiceMock.Verify(s => s.VerifyOtp(It.IsAny<SMSMethodEnum>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
        //    _userManagerMock.Verify(u => u.CreateAsync(It.IsAny<ApplicationUser<string>>(), It.IsAny<string>()), Times.Once);
        //    _userPasswordServiceMock.Verify(u => u.AddUserPassword(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
        //    _unitOfWorkMock.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Once);
        //    _mailSenderMock.Verify(m => m.SendMailAsync(It.IsAny<SendEmailInputDto>(), It.IsAny<CancellationToken>()), Times.Once);
        //}

     }

}