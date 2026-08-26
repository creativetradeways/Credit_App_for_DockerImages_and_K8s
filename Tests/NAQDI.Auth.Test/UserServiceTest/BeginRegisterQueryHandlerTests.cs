using MediatR;
using Moq;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Authentication.Input;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Test.Mock;
using CREDIT.Auth.Core.Dto.SMS;
using CREDIT.Integration.Core.Dto.BlackList;
using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.InPut;
using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using static System.Net.WebRequestMethods;
using System.Reflection;
using CREDIT.Integration.Core.Enum;
using CREDIT.Auth.Application.Services.Register.Queries.BeginRegisteration;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Application.Services.BlackList.Queries.GetClientStatus;

namespace CREDIT.Auth.Test.UserServiceTest
{
    public class BeginRegisterQueryHandlerTests
    {
        private readonly Mock<IApplicationUserManager> _mockUserManager;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<AuthAppSettingsConfiguration> _mockSettings;
        private readonly Mock<IAuthSmsNotification> _mockSmsProvider;
        private readonly Mock<IYakeenService> _mockYakeenService;
        private readonly Mock<IMobileVerificationService> _mockMobileVerificationService;
        private readonly Mock<IAuthUtilities> _mockUtilities;
        private readonly Mock<IMediator> _mockMediator;
        private readonly Mock<GlobalInfo> _mockGlobalInfo  ;
        private readonly BeginRegisterQueryHandler _handler;
        public BeginRegisterQueryHandlerTests()
        {

            _mockUserManager = new Mock<IApplicationUserManager>();
            _mockUnitOfWork = MockAuthUnitOfWorkWrapper.GetMock();

            _mockSettings = new Mock<AuthAppSettingsConfiguration>();
            _mockSmsProvider = new Mock<IAuthSmsNotification>();
            _mockYakeenService = new Mock<IYakeenService>();
            _mockMobileVerificationService = new Mock<IMobileVerificationService>();
            _mockUtilities = new Mock<IAuthUtilities>();
            _mockMediator = new Mock<IMediator>();
            _mockGlobalInfo = new Mock<GlobalInfo>();
            _mockGlobalInfo.SetupGet(g => g.Lang).Returns("ar");
            _mockGlobalInfo.SetupGet(g => g.channel).Returns("1");

            _mockSettings.SetupGet(g => g.Settings).Returns(new Settings { OtpExpiryDateMinutes = 10 });

           
            _handler = new BeginRegisterQueryHandler(
                _mockUserManager.Object,
                _mockUnitOfWork.Object,
                _mockSettings.Object,
                _mockSmsProvider.Object,
                _mockYakeenService.Object,
                _mockMobileVerificationService.Object,
                _mockUtilities.Object,
                _mockMediator.Object,
                _mockGlobalInfo.Object
            );
        }

        [Fact]
        public async Task Handle_ClientIsBlocked_ThrowsAppException()
        {
            // Arrange
            var request = new BeginRegisterQuery

              (new BeginRegisterInput
              {
                  ClientId = "123",
                  Email = "test@example.com",
                  PhoneNumber = "1234567890",
                  Disclaimer = true,
                  ClientDateOfBirth = "11-11-2000"
              }
              );
             

            var clientStatus = new CREDIT.Integration.Core.Dto.IDto.BaseOutput<GetClientStatusOutput>
            {
                ErrorCode = CREDIT.Integration.Core.Dto.IDto.BaseOutput<GetClientStatusOutput>.ErrorCodes.Success,
                Result = new GetClientStatusOutput
                {
                    Blocked = true
                }
            };

         

            _mockMediator.Setup(m => m.Send(It.IsAny<BlackListQuery>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync( clientStatus );

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(request, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_UserAlreadyExists_ThrowsAppException()
        {
            // Arrange

             var request = new BeginRegisterQuery
            (
                 new BeginRegisterInput
                {
                    ClientId = "1234567890",
                    Email = "test@example.com",
                    PhoneNumber = "0584561230",
                    Disclaimer = true,
                    ClientDateOfBirth = "11-11-2000"
                 }
            );

            var clientStatus = new CREDIT.Integration.Core.Dto.IDto.BaseOutput<GetClientStatusOutput>
            {
                ErrorCode = CREDIT.Integration.Core.Dto.IDto.BaseOutput<GetClientStatusOutput>.ErrorCodes.Success,
                Result = new GetClientStatusOutput
                {
                    Blocked = false
                }
            };

            var existingUser = new ApplicationUser<string>
            {
                PhoneNumber = "0584561230",
                Email = "test@example.com",
                ClientId = "1234567890"
            };

            _mockMediator.Setup(m => m.Send(It.IsAny<BlackListQuery>(), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(clientStatus);

            _mockUserManager.Setup(u => u.GetUser(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()))
                            .ReturnsAsync(existingUser);

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(request, CancellationToken.None));
        }


        [Fact]
        public async Task Handle_ShouldThrowException_WhenDisclaimerIsFalse()
        {
            // Arrange
            var request = new BeginRegisterQuery

             (new BeginRegisterInput
             { 
                 Disclaimer = false, 
             }
             );

            var token = CancellationToken.None;

            // Act & Assert
            Assert.ThrowsAsync<AppException>(async () => await _handler.Handle(request, token));
        }

        [Fact]
        public async Task Handle_ShouldThrowException_WhenYakeenClientNotFound()
        {
            // Arrange
            var request = new BeginRegisterQuery ( new BeginRegisterInput { Disclaimer = true, ClientId = "12345", ClientDateOfBirth = "11-11-2000" });
            var token = CancellationToken.None;

            _mockYakeenService.Setup(y => y.SaudiOrNonSaudiByNin(It.IsAny<string>(), It.IsAny<string>(), token))
                .ReturnsAsync(new CREDIT.Integration.Core.Dto.IDto.BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO> { ErrorCode = CREDIT.Integration.Core.Dto.IDto.BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.NotFound });

            // Act & Assert
            Assert.ThrowsAsync<AppException>(async () => await _handler.Handle(request, token));
        }


        [Fact]
        public async Task Handle_ShouldThrowException_WhenPhoneNumberNotCorrect()
        {
            // Arrange
            var request = new BeginRegisterQuery ( new BeginRegisterInput { Disclaimer = true, ClientId = "12345", ClientDateOfBirth = "11-11-2000", PhoneNumber = "1234567890" } );
            var token = CancellationToken.None;

            _mockYakeenService.Setup(y => y.SaudiOrNonSaudiByNin(It.IsAny<string>(), It.IsAny<string>(), token))
                .ReturnsAsync(new CREDIT.Integration.Core.Dto.IDto.BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO> { ErrorCode = CREDIT.Integration.Core.Dto.IDto.BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success });

            //_mockMobileVerificationService.Setup(m => m.VerifyMobileNumber(It.IsAny<MobileVerificationInPutDTO>(), token))
            //    .ReturnsAsync(new CREDIT.Integration.Core.Dto.IDto.BaseOutput<MobileVerificationOutPutDTO> { ErrorCode = CREDIT.Integration.Core.Dto.IDto.BaseOutput<MobileVerificationOutPutDTO>.ErrorCodes.Failed });

            // Act & Assert
            Assert.ThrowsAsync<AppException>(async () => await _handler.Handle(request, token));
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenAllConditionsAreMet()
        {
            var clientStatus = new CREDIT.Integration.Core.Dto.IDto.BaseOutput<GetClientStatusOutput>
            {
                ErrorCode = CREDIT.Integration.Core.Dto.IDto.BaseOutput<GetClientStatusOutput>.ErrorCodes.Success,
                Result = new GetClientStatusOutput
                {
                    Blocked = false
                }
            };

            _mockMediator.Setup(m => m.Send(It.IsAny<BlackListQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(clientStatus);
            // Arrange
            var request = new BeginRegisterQuery(new BeginRegisterInput { Disclaimer = true, ClientId = "1234", ClientDateOfBirth = "11-11-2000", PhoneNumber = "966551234560", Email = "test@test.com", ProductType = 1 });
            var token = CancellationToken.None;

            _mockYakeenService.Setup(y => y.SaudiOrNonSaudiByNin(It.IsAny<string>(), It.IsAny<string>(), token))
                .ReturnsAsync(new CREDIT.Integration.Core.Dto.IDto.BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO> { ErrorCode = 
                CREDIT.Integration.Core.Dto.IDto.BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success });

            _mockMobileVerificationService.Setup(m => m.VerifyMobileNumber(It.IsAny<MobileVerificationInPutDTO>(), token))
                .ReturnsAsync(new CREDIT.Integration.Core.Dto.IDto.BaseOutput<MobileVerificationOutPutDTO>
                {
                    ErrorCode = CREDIT.Integration.Core.Dto.IDto.BaseOutput<MobileVerificationOutPutDTO>.ErrorCodes.Success
                });
            //_mockUtilities.Setup(u => u.GetOtpRandom()).Returns(1234);

            //UserOTP newOtp = UserOTP.CreateUserOTP(SMSMethodEnum.RegisterOTP.ToString(), "123", "966564249296", "a@a.com", "1234", 5);

            //_mockSmsProvider.Setup(s => s.SendSmsAsync(It.IsAny<AuthSMSRequestDTO>(), token)).ReturnsAsync(true);

            // Act
            var result = await _handler.Handle(request, token);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("1234", result.OTP);
        }

    }
}
