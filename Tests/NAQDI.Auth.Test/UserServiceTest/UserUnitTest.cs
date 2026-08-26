using MediatR;
using Moq;
using Microsoft.AspNetCore.Mvc;
using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Enum;
using Microsoft.AspNetCore.Identity;
using CREDIT.Integration.Application.Services;
using CREDIT.Auth.Core.Helpers;
using YamlDotNet.Serialization;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Test.Mock;
using CREDIT.Auth.Core.Global;
using CREDIT.Integration.Application.Services.Interfaces;

namespace CREDIT.Auth.Test.UserServiceTest
{
    public class UserUnitTest
    {

        private Mock<IMediator> _mediatorMock;
        private Mock<IApplicationUserManager> _userManager;
        private Mock<IUnitOfWork> _unitOfWork;
        private Mock<IAuthEmailNotification> _mailSender;
        private Mock<AuthAppSettingsConfiguration> _settings;
        private Mock<IAuthSmsNotification> _smsProvider;
        private Mock<IYakeenService> _YakeenService;
        //private Mock<IMobileVerificationService> _mobileVerificationService;
        private Mock<INafathService> _service;
        private Mock<IAuthUtilities> _utilities;
        private readonly Mock<GlobalInfo> _mockGlobalInfo;



        public UserUnitTest()
        {
            _mediatorMock = new Mock<IMediator>();
            _userManager = new Mock<IApplicationUserManager>();
            _unitOfWork = MockAuthUnitOfWorkWrapper.GetMock();
            _mailSender = new Mock<IAuthEmailNotification>();
            _settings = new Mock<AuthAppSettingsConfiguration>();
            _smsProvider = new Mock<IAuthSmsNotification>();
            _YakeenService = new Mock<IYakeenService>();
            //_mobileVerificationService = new Mock<IMobileVerificationService>();
            _service = new Mock<INafathService>();
            _utilities = new Mock<IAuthUtilities>();
            _mockGlobalInfo = new Mock<GlobalInfo>();


        }

        //[Fact]
        //public async Task BeginRegisterQueryTest()
        //{
        //    var controller = new AuthenticateController(_mediatorMock.Object);

        //    var input = new Core.Dto.Authentication.Input.BeginRegisterInput
        //    {
        //        ClientDateOfBirth = "11-11-2000",
        //        ClientId = "1234567890",
        //        Disclaimer = true,
        //        Email = "test@yopmail.com",
        //        Password = "Admin@1234",
        //        ProductType = (int)ProductTypeEnum.PersonalLoan,
        //        PhoneNumber = "0584561230"
        //    };
        //    var result = await controller.BeginRegister(input, new CancellationToken());

        //    var viewResult = Assert.IsType<ActionResult<BeginRegisterOutput>>(result);

        //    var model = Assert.IsType<BeginRegisterOutput>(viewResult.Result);

        //    Assert.Equal(true, model.Succes);


        //}

        //[Fact]
        //public async Task TaskRegister()
        //{

        //    var handler = new BeginRegisterQueryHandler(
        //       _userManager.Object
        //    , _unitOfWork.Object
        //    , _settings.Object
        //    , _smsProvider.Object
        //    , _YakeenService.Object
        //    , _mobileVerificationService.Object
        //    , _utilities.Object
        //    , _mediatorMock.Object
        //    , _mockGlobalInfo.Object);

        //    var input = new Core.Dto.Authentication.Input.BeginRegisterInput
        //    {
        //        ClientDateOfBirth = "11-11-2000",
        //        ClientId = "1234567890",
        //        Disclaimer = true,
        //        Email = "test@yopmail.com",
        //        Password = "Admin@1234",
        //        ProductType = (int)ProductTypeEnum.PersonalLoan,
        //        PhoneNumber = "0584561230"
        //    };
        //    var command = new BeginRegisterQuery(input);

        //    // Act
        //    var result = await handler.Handle(command, CancellationToken.None);

        //    // Assert
        //    Assert.Equal(result.Succes, true);
        //}

    }



}