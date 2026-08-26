using MediatR;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Core;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.Services.UserEligibility;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.PersonalLoan.Application.Services.Funding.Queries;
using CREDIT.PersonalLoan.Application.Services.Inquiry.Commands.InitInquiryCommand;
using CREDIT.PersonalLoan.Application.Services.Inquiry.Commands.SubmitInquiry;
using CREDIT.PersonalLoan.Application.Tests.Mock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Integration.Application.Services.Interfaces;


namespace CREDIT.PersonalLoan.Application.Tests.Inquiry.Commands
{
    public class SubmitInquiryTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWork;
        private readonly Mock<GlobalInfo> _globalInfo;
        private readonly Mock<IYakeenService> _yakeenService;
        private readonly Mock<IUserEligibility> _userEligibility;
        private readonly Mock<AppSettingsConfiguration> _settings;
        private readonly Mock<IDakhleeService> _dakhleeService;
        private readonly Mock<IUtilities> _utilities;
        private readonly Mock<IMediator> _mediator;

        private readonly SubmitInquiryCommandHandler _handler;

        public SubmitInquiryTests()
        {
            // Arrange
            _globalInfo = new Mock<GlobalInfo>();

            _unitOfWork = MockUnitOfWorkWrapper.GetMock();
            _yakeenService = new Mock<IYakeenService>();
            _dakhleeService = new Mock<IDakhleeService>();
            _userEligibility = new Mock<IUserEligibility>();
            _mediator = new Mock<IMediator>();
            _settings = new Mock<AppSettingsConfiguration>();
            _utilities = new Mock<IUtilities>();

            //_settings.SetupGet(g => g.ExpirySettings).Returns(new ExpirySettings { OtpExpiryDateMinutes = 10 });
            //_globalInfo.SetupGet(g => g.Lang).Returns("ar");
            //_globalInfo.SetupGet(g => g.channel).Returns("1");
            //_globalInfo.SetupGet(g => g.UserId).Returns("1");

            _handler = new SubmitInquiryCommandHandler(
                _unitOfWork.Object,
                _globalInfo.Object,
                _yakeenService.Object,
                _userEligibility.Object,
                _settings.Object,
                _dakhleeService.Object,
                _utilities.Object,
                _mediator.Object);
        }

        [Fact]
        public async Task DisclaimerNotAccepted_ThrowsAppException()
        {
            // Arrange
            var request = new SubmitInquiryCommand( new SubmitInquiryInputDto { Disclaimer = false } );

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(request, CancellationToken.None));
        }

        [Fact]
        public async Task CanNotGetFunding_ReturnsOutputWithRemainingHours()
        {
            // Arrange
            var request = new SubmitInquiryCommand
            (
                new SubmitInquiryInputDto
                {
                    Disclaimer = true,
                    ClientId = "123"
                }
            );

            var canGetFundingOutput = new CanGetFundingOutputDto
            {
                CanGetFunding = false,
                RemainingHoursToGetFunding = 10
            };

            _mediator.Setup(m => m.Send(It.IsAny<CanGetFundingCommand>(), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(canGetFundingOutput);

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.False(result.Status);
            Assert.Equal(10, result.Remaining);
        }

        [Fact]
        public async Task Handle_YakeenClientError_ThrowsAppException()
        {
            // Arrange
            var request = new SubmitInquiryCommand
            (new SubmitInquiryInputDto
                {
                    Disclaimer = true,
                    ClientId = "123",
                    ClientDateOfBirth = "01-01-2000"
                });

            var canGetFundingOutput = new CanGetFundingOutputDto
            {
                CanGetFunding = true
            };

            var yakeenOutput = new BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>
            {
                ErrorCode = BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Failed
            };

            _mediator.Setup(m => m.Send(It.IsAny<CanGetFundingCommand>(), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(canGetFundingOutput);

            _yakeenService.Setup(y => y.SaudiOrNonSaudiByNin(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                              .ReturnsAsync(yakeenOutput);

            // Act & Assert
            await Assert.ThrowsAsync<CREDIT.Auth.Core.Global.AppException>(() => _handler.Handle(request, CancellationToken.None));
        }

        [Fact]
        public async Task InvalidDate_ThrowsAppException()
        {
            // Arrange
            var request = new SubmitInquiryCommand
            (
                new SubmitInquiryInputDto
                {
                    Disclaimer = true,
                    ClientId = "123",
                    ClientDateOfBirth = "invalid-date"
                });

            var canGetFundingOutput = new CanGetFundingOutputDto
            {
                CanGetFunding = true
            };

            var yakeenOutput = new BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>
            {
                ErrorCode = BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success,
                Result = new YakeenSaudiOrNonSauidiByNinOutPutDTO()
            };

            _mediator.Setup(m => m.Send(It.IsAny<CanGetFundingCommand>(), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(canGetFundingOutput);

            _yakeenService.Setup(y => y.SaudiOrNonSaudiByNin(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                              .ReturnsAsync(yakeenOutput);

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(request, CancellationToken.None));
        }

        [Fact]
        public async Task ValidRequest_ValidateUserEligibilityForLoan()
        {
            // Arrange
            var request = new SubmitInquiryCommand
            (new SubmitInquiryInputDto
                {
                    Disclaimer = true,
                    ClientId = "123",
                    ClientDateOfBirth = "01-01-2000",
				    BasicMonthlySalary = 5000
                });

            var canGetFundingOutput = new CanGetFundingOutputDto
            {
                CanGetFunding = true
            };

            var yakeenOutput = new BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>
            {
                ErrorCode = BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success,
                Result = new YakeenSaudiOrNonSauidiByNinOutPutDTO
                {
                    personIdInfo = new PersonIdInfo { idExpirationDate = "2050-01-01" },
                    personBasicInfo = new personBasicInfo { firstNameT = "Test" }
                }
            };

            _mediator.Setup(m => m.Send(It.IsAny<CanGetFundingCommand>(), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(canGetFundingOutput);

            _yakeenService.Setup(y => y.SaudiOrNonSaudiByNin(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                              .ReturnsAsync(yakeenOutput);

            _globalInfo.Setup(g => g.UserId).Returns("1");
            _settings.SetupGet(g => g.QuotationEligibility).Returns(new QuotationEligibility
            {
                MinAgeSaudi = 18,
                MinAgeNonSaudi = 23,
                MinSalary = 4000
            });
            _settings.SetupGet(g => g.YakeenSettings).Returns(new YakeenSettings
            {
                SaudiExpiration = 90,
                NonSaudiExpiration = 12
            });

            _utilities.Setup(u => u.GetNewReferenceId()).Returns("ref123");
            var user = User.CreateTheUser("123", "", "", "", "123", "2000-01-01", 1);

            _unitOfWork.Setup(u => u.User.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
               .ReturnsAsync(user);

            //_dakhleeService.Setup(u => u.JoinDateAccepted(It.IsAny<DakhleeClient>(), It.IsAny<CancellationToken>()))
            //   .Returns( (true, 0));

            _userEligibility.Setup(c => c.ValidateUserEligibilityForLoan(                
                request.input.ClientId,
                request.input.BasicMonthlySalary,
                yakeenOutput.Result.personIdInfo.idExpirationDate,
                yakeenOutput.Result.personBasicInfo.firstNameT,
                It.IsAny<int>(),
                _settings.Object.QuotationEligibility,
                _settings.Object.YakeenSettings));

            // Act
            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            //_userEligibility.Verify(
            //u => u.ValidateUserEligibilityForLoan(
            //    It.IsAny<string>(),
            //    It.IsAny<decimal>(),
            //    It.IsAny<string>(),
            //    It.IsAny<string>(),
            //    It.IsAny<int>(),
            //    It.IsAny<QuotationEligibility>(),
            //    It.IsAny<YakeenSettings>()), Times.Once);

            _unitOfWork.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Once);
            _unitOfWork.Verify(u => u.InquiryRequest.AddAsync(It.IsAny<InquiryRequest>(), It.IsAny<CancellationToken>()), Times.Once);
            Assert.Equal("ref123", result.ExternalId);
        }

        [Fact]
        public async Task Handle_JoinDateNotAccepted_ThrowsAppException()
        {
            // Arrange
            var request = new SubmitInquiryCommand
            (new SubmitInquiryInputDto
                {
                    Disclaimer = true,
                    ClientId = "123",
                    ClientDateOfBirth = "01-01-2000",
				    BasicMonthlySalary = 5000
                });

            var canGetFundingOutput = new CanGetFundingOutputDto
            {
                CanGetFunding = true
            };

            var yakeenOutput = new BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>
            {
                ErrorCode = BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success,
                Result = new YakeenSaudiOrNonSauidiByNinOutPutDTO
                {
                    personIdInfo = new PersonIdInfo { idExpirationDate = "2050-01-01" },
                    personBasicInfo = new personBasicInfo { firstNameT = "Test" }
                }
            };

            var dakhleeClient = new DakhleeClient { Id = 1 };

            _mediator.Setup(m => m.Send(It.IsAny<CanGetFundingCommand>(), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(canGetFundingOutput);

            _yakeenService.Setup(y => y.SaudiOrNonSaudiByNin(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                              .ReturnsAsync(yakeenOutput);

            _dakhleeService.Setup(d => d.GetDakhleeClientByNin(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                               .ReturnsAsync(dakhleeClient);

            //_dakhleeService.Setup(d => d.JoinDateAccepted(It.IsAny<DakhleeClient>(), It.IsAny<CancellationToken>()))
            //                   .Returns((false, 3));

            _globalInfo.Setup(g => g.UserId).Returns("1");

            // Act & Assert
            var exception = await Assert.ThrowsAsync<AppException>(() => _handler.Handle(request, CancellationToken.None));

            Assert.Contains("To Get Finance Quotations", exception.Message);
        }
    }
}
