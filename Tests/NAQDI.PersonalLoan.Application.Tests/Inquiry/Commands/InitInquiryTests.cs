//using MediatR;
//using CREDIT.Application.DTO.Dto.CREDIT.Inquiry.Input;
//using CREDIT.Application.DTO.Dto.CREDIT.Inquiry.Output;
//using CREDIT.Core.Entities.Inquiry;
//using CREDIT.Core.Global;
//using CREDIT.Core.UnitOfWork;
//using CREDIT.Integration.Application.Integration.Services.Integration.Interfaces;
//using CREDIT.Integration.Core.Dto.BlackList;
//using CREDIT.Integration.Core.Dto.IDto;
//using CREDIT.Integration.Core.Dto.Integeration.Providers;
//using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
//using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
//using CREDIT.PersonalLoan.Application.Services.Inquiry.Commands.InitInquiryCommand;
//using CREDIT.PersonalLoan.Application.Tests.Mock;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Reflection;
//using System.Reflection.Metadata;
//using System.Text;
//using System.Threading.Tasks;
//using CREDIT.Integration.Application.Services.Integration.BlackList.Queries.GetClientStatus;

//namespace CREDIT.PersonalLoan.Application.Tests.Inquiry.Commands
//{
//    public class InitInquiryTests
//    {
//        private Mock<IUnitOfWork> _unitOfWork;
//        private Mock<GlobalInfo> _globalInfo;
//        private readonly Mock<IYakeenService> _yakeenService;
//        private readonly Mock<IDakhleeService> _dakhleeService;
//        private readonly Mock<IMediator> _mediator;
        
//        private readonly InitInquiryCommandHandler _handler;
//        public InitInquiryTests()
//        {
//            // Arrange
//            _globalInfo = new Mock<GlobalInfo>();

//            _unitOfWork = MockUnitOfWorkWrapper.GetMock();
//            _yakeenService = new Mock<IYakeenService>();
//            _dakhleeService = new Mock<IDakhleeService>();
//            _mediator = new Mock<IMediator>();

//            _handler = new InitInquiryCommandHandler(
//                _unitOfWork.Object,
//                _globalInfo.Object,
//                _yakeenService.Object,
//                _dakhleeService.Object,
//                _mediator.Object);
            
//        }

//        [Fact]
//        public async Task ClientIsBlocked_ThrowsAppException()
//        {
//            // Arrange
//            var request = new InitInquiryCommand
//              (new InitInquiryInputDto
//              {
//                  ClientId = "123",
//                  ClientDateOfBirth = "11-11-2000"
//              });


//            var clientStatus = new BaseOutput<GetClientStatusOutput>
//            {
//                ErrorCode = BaseOutput<GetClientStatusOutput>.ErrorCodes.Success,
//                Result = new GetClientStatusOutput
//                {
//                    Blocked = true
//                }
//            };

//            _mediator.Setup(m => m.Send(It.IsAny<BlackListQuery>(), It.IsAny<CancellationToken>()))
//                    .ReturnsAsync(clientStatus);

//            //Act & Assert
//            await Assert.ThrowsAsync<CREDIT.Core.Global.AppException>(() => _handler.Handle(request, CancellationToken.None));
//        }

//        [Fact]
//        public async Task YakeenClientNotFound_ThrowsAppException()
//        {
//            // Arrange
//            var request = new InitInquiryCommand
//              (new InitInquiryInputDto
//              {
//                  ClientId = "123",
//                  ClientDateOfBirth = "11-11-2000"
//              });


//            var clientStatus = new BaseOutput<GetClientStatusOutput>
//            {
//                ErrorCode = BaseOutput<GetClientStatusOutput>.ErrorCodes.Success,
//                Result = new GetClientStatusOutput
//                {
//                    Blocked = false
//                }
//            };

//            //Act
//            _mediator.Setup(m => m.Send(It.IsAny<BlackListQuery>(), It.IsAny<CancellationToken>()))
//                    .ReturnsAsync(clientStatus);

//            _yakeenService.Setup(y => y.SaudiOrNonSaudiByNin(It.IsAny<string>(), It.IsAny<string>(), CancellationToken.None))
//            .ReturnsAsync(
//                new BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>
//                {
//                    ErrorCode = BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.NotFound
//                });

//            // Assert
//            await Assert.ThrowsAsync< CREDIT.Auth.Core.Global.AppException >(() => _handler.Handle(request, CancellationToken.None));
//        }

//        [Fact]
//        public async Task UserNotFound_ReturnOutput()
//        {
//            // Arrange

//            var request = new InitInquiryCommand
//              (new InitInquiryInputDto
//              {
//                  ClientId = "123",
//                  ClientDateOfBirth = "11-11-2000"
//              });


//            var clientStatus = new BaseOutput<GetClientStatusOutput>
//            {
//                ErrorCode = BaseOutput<GetClientStatusOutput>.ErrorCodes.Success,
//                Result = new GetClientStatusOutput
//                {
//                    Blocked = false
//                }
//            };

//            //Act
//            _mediator.Setup(m => m.Send(It.IsAny<BlackListQuery>(), It.IsAny<CancellationToken>()))
//                    .ReturnsAsync(clientStatus);

//            _yakeenService.Setup(y => y.SaudiOrNonSaudiByNin(It.IsAny<string>(), It.IsAny<string>(), CancellationToken.None))
//            .ReturnsAsync(
//                new BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>
//                {
//                    ErrorCode = BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success
//                });

//            // Assert
//            var output = await _handler.Handle(request, CancellationToken.None);
//            Assert.Null(output.JobSectorCode);

//        }

//        [Fact]
//        public async Task UserFound_ReturnOutput()
//        {
//            // Arrange

//            var request = new InitInquiryCommand
//              (new InitInquiryInputDto
//              {
//                  ClientId = "123",
//                  ClientDateOfBirth = "11-11-2000"
//              });

//            var clientStatus = new BaseOutput<GetClientStatusOutput>
//            {
//                ErrorCode = BaseOutput<GetClientStatusOutput>.ErrorCodes.Success,
//                Result = new GetClientStatusOutput
//                {
//                    Blocked = false
//                }
//            };

//            //Act            
//            _globalInfo.SetupGet(g => g.UserId).Returns("1");

//            _mediator.Setup(m => m.Send(It.IsAny<BlackListQuery>(), It.IsAny<CancellationToken>()))
//                    .ReturnsAsync(clientStatus);

//            _yakeenService.Setup(y => y.SaudiOrNonSaudiByNin(It.IsAny<string>(), It.IsAny<string>(), CancellationToken.None))
//            .ReturnsAsync(
//                new BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>
//                {
//                    ErrorCode = BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success
//                });

//            _dakhleeService.Setup(y => y.GetDakhleeClientByNin(It.IsAny<string>(), CancellationToken.None))
//            .ReturnsAsync(
//                new DakhleeClient
//                {
//                    ClientId = "1",
//                    IsGoverment = true,
//                    TotalAllownces = "0",
//                    BasicSalary = "1",
//                    TotalDeductions = "0"
//                });

//            // Assert
//            var output = await _handler.Handle(request, CancellationToken.None);
//            Assert.Equal(1, output.BaiscMonthlySalary );

//        }
//    }
//}
