using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Components.Forms;
using CREDIT.Application.DTO.Dto.Notification.Input;
using CREDIT.Application.DTO.Dto.Notification.Output;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
using CREDIT.Core.Dto.Funding.Output;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Funding;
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
using CREDIT.PersonalLoan.Application.Mapper;

namespace CREDIT.PersonalLoan.Application.Tests.Funding.Queries
{
    public class GetFundingByNotificationTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWork;        
        private readonly Mock<GlobalInfo> _globalInfo;
        private readonly Mock<IMediator> _mediator;
        
        private readonly GetFundingByNotificationCommandHandler _handler;
        private readonly TestableGetFundingByNotificationCommandHandler _handler2;
        private readonly TestableGetFundingByNotificationCommandHandler _handler3;

        public GetFundingByNotificationTests()
        {
            _unitOfWork = MockUnitOfWorkWrapper.GetMock();
            _mediator = new Mock<IMediator>();
            _globalInfo = new Mock<GlobalInfo>();

            _handler = new GetFundingByNotificationCommandHandler(_unitOfWork.Object, _mediator.Object, _globalInfo.Object);
            _handler2 = new TestableGetFundingByNotificationCommandHandler(_unitOfWork.Object, _mediator.Object, _globalInfo.Object, "mockedFileName");
            _handler3 = new TestableGetFundingByNotificationCommandHandler(_unitOfWork.Object, _mediator.Object, _globalInfo.Object, null);
    }

        [Fact]
        public async Task ValidationFailures_ThrowsAppException()
        {
            // Arrange
            var invalidReferenceId = new GetFundingByNotificationCommand(
                new FundingResponseDto { ReferenceId = "", QuotationNo = "Q123" },
                (int)ProductTypeEnum.PersonalLoan);
            var invalidQuotationNo = new GetFundingByNotificationCommand(
                new FundingResponseDto { ReferenceId = "R123", QuotationNo = "" },
                (int)ProductTypeEnum.PersonalLoan);
            var invalidQuotationExpiryDate = new GetFundingByNotificationCommand(
                new FundingResponseDto { ReferenceId = "R123", QuotationNo = "Q123"},
                (int)ProductTypeEnum.PersonalLoan);
            var invalidLoanStartDate = new GetFundingByNotificationCommand(
                new FundingResponseDto { ReferenceId = "R123", QuotationNo = "Q123", QuotationExpiryDate = DateTime.Now },
                (int)ProductTypeEnum.PersonalLoan);
            var invalidLoanEndDate = new GetFundingByNotificationCommand(
                new FundingResponseDto { ReferenceId = "R123", QuotationNo = "Q123", QuotationExpiryDate = DateTime.Now, LoanStartDate = DateTime.Now },
                (int)ProductTypeEnum.PersonalLoan);

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(invalidReferenceId, CancellationToken.None));
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(invalidQuotationNo, CancellationToken.None));
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(invalidQuotationExpiryDate, CancellationToken.None));
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(invalidLoanStartDate, CancellationToken.None));
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(invalidLoanEndDate, CancellationToken.None));
        }

        [Fact]
        public async Task FundingResponseNotFound_ThrowsAppException()
        {
            // Arrange
            var command = new GetFundingByNotificationCommand(
                new FundingResponseDto { 
                    ReferenceId = "NotFoundId", 
                    QuotationNo = "Q123",
                    QuotationExpiryDate = DateTime.Now,
                    LoanStartDate = DateTime.Now,
                    LoanEndDate = DateTime.Now
                },
                (int)ProductTypeEnum.PersonalLoan);

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task UserNotFound_ThrowsAppException()
        {
            // Arrange
            var command = new GetFundingByNotificationCommand(
                new FundingResponseDto
                {
                    ReferenceId = "NotFoundUser",
                    QuotationNo = "Q123",
                    QuotationExpiryDate = DateTime.Now,
                    LoanStartDate = DateTime.Now,
                    LoanEndDate = DateTime.Now
                },
                (int)ProductTypeEnum.PersonalLoan);

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Success_ReturnsNotificationOutputDto()
        {
            // Arrange
            var command = new GetFundingByNotificationCommand(
                new FundingResponseDto
                {
                    ReferenceId = "123",
                    QuotationNo = "Q123",
                    QuotationExpiryDate = DateTime.Now,
                    LoanStartDate = DateTime.Now,
                    LoanEndDate = DateTime.Now,
                    Attachmentfromfinanceprovider = new List<AttachmentDto>(),
                    AttachmentToUploadByClient = new List<AttachmentToUploadByClientOutPut>()
                },
                (int)ProductTypeEnum.PersonalLoan);

            _mediator.Setup(m => m.Send(It.IsAny<SentToUserQuery>(), It.IsAny<CancellationToken>()));                

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
           Assert.Equal(0, result.StatusCode);
        }

        [Fact]
        public async Task AttachmentNameIsNotNullOfAttachmentFromFinanceProvider_Success()
        {
            // Arrange
            var command = new GetFundingByNotificationCommand(
                new FundingResponseDto
                {
                    ReferenceId = "123",
                    QuotationNo = "Q123",
                    QuotationExpiryDate = DateTime.Now,
                    LoanStartDate = DateTime.Now,
                    LoanEndDate = DateTime.Now,
                    Attachmentfromfinanceprovider = new List<AttachmentDto> {
                        new AttachmentDto { AttachmentCode = 1 }
                    },
                    AttachmentToUploadByClient = new List<AttachmentToUploadByClientOutPut>()
                },
                (int)ProductTypeEnum.PersonalLoan);

            _mediator.Setup(m => m.Send(It.IsAny<SentToUserQuery>(), It.IsAny<CancellationToken>()));

            // Act
            var result = await _handler2.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.StatusCode);
        }

        [Fact]
        public async Task AttachmentNameIsNullOfAttachmentFromFinanceProvider_ThrowException()
        {
            // Arrange
            var command = new GetFundingByNotificationCommand(
                new FundingResponseDto
                {
                    ReferenceId = "123",
                    QuotationNo = "Q123",
                    QuotationExpiryDate = DateTime.Now,
                    LoanStartDate = DateTime.Now,
                    LoanEndDate = DateTime.Now,
                    Attachmentfromfinanceprovider = new List<AttachmentDto> {
                        new AttachmentDto { AttachmentCode = 1 }
                    },
                    AttachmentToUploadByClient = new List<AttachmentToUploadByClientOutPut>()
                },
                (int)ProductTypeEnum.PersonalLoan);

            _mediator.Setup(m => m.Send(It.IsAny<SentToUserQuery>(), It.IsAny<CancellationToken>()));

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task HasAttachmentToUploadByClientOutPut_Success()
        {
            // Arrange
            var command = new GetFundingByNotificationCommand(
                new FundingResponseDto
                {
                    ReferenceId = "123",
                    QuotationNo = "Q123",
                    QuotationExpiryDate = DateTime.Now,
                    LoanStartDate = DateTime.Now,
                    LoanEndDate = DateTime.Now,

                    Attachmentfromfinanceprovider = new List<AttachmentDto> (),
                    AttachmentToUploadByClient = new List<AttachmentToUploadByClientOutPut> { 
                    new AttachmentToUploadByClientOutPut{
                        AttachmentCode = AttachmentEnum.LoanProposal, 
                        AttachmentNameAr = "", 
                        AttachmentNameEn = "" }
                    }
                },
                (int)ProductTypeEnum.PersonalLoan);

            _mediator.Setup(m => m.Send(It.IsAny<SentToUserQuery>(), It.IsAny<CancellationToken>()));

            // Act
            var result = await _handler2.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.StatusCode);
        }
    }

    public class TestableGetFundingByNotificationCommandHandler : GetFundingByNotificationCommandHandler
    {
        string? _mockedFileName;
        public TestableGetFundingByNotificationCommandHandler(
            IUnitOfWork unitOfWork,
            IMediator mediator,
            GlobalInfo globalInfo,
            string? mockedFileName)
            : base(unitOfWork, mediator, globalInfo)
        {
            _mockedFileName = mockedFileName;
        }

        protected override string UploadfundingResponseFile(AttachmentDto item, CancellationToken token)
        {
            return _mockedFileName;
        }
    }

}
