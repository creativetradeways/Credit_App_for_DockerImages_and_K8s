using MediatR;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.PersonalLoan.Application.Services.Funding.Queries.GeFundingFile;
using CREDIT.PersonalLoan.Application.Tests.Mock;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.PersonalLoan.Application.Services.FileServic.Commands.GetFile;

namespace CREDIT.PersonalLoan.Application.Tests.Funding.Queries
{
    public class GeFundingFileTests
    {
        private readonly Mock<IMediator> _mediator;
        private readonly Mock<IUnitOfWork> _unitOfWork;
        GeFundingFileCommandHandler _handler;
        public GeFundingFileTests()
        {
            _unitOfWork = MockUnitOfWorkWrapper.GetMock();
            _mediator = new Mock<IMediator>();

            _handler = new GeFundingFileCommandHandler(_unitOfWork.Object, _mediator.Object);

        }

        [Fact]
        public async Task FundingResponseNotFound_ThrowsAppException()
        {
            // Arrange
            var command = new GeFundingFileCommand(
                new DownloadFundingDocumentInputDto { ReferenceId = "notFound", AttachmentCode = 123 });

            //Act
            //Assert
            await Assert.ThrowsAsync<AppException>(()=> _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task AttachmentNotFound_ThrowsAppException()
        {
            // Arrange
            var command = new GeFundingFileCommand(
                new DownloadFundingDocumentInputDto { ReferenceId = "123", AttachmentCode = 0 });

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task FileNotFound_ThrowsAppException()
        {
            // Arrange
            var command = new GeFundingFileCommand(
                new DownloadFundingDocumentInputDto { ReferenceId = "123", AttachmentCode = 123 });

            byte[] data = null;
            _mediator.Setup(m => m.Send(It.IsAny<GetFileQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(data);

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_Success_ReturnsFile()
        {
            // Arrange
            var command = new GeFundingFileCommand(
                new DownloadFundingDocumentInputDto { ReferenceId = "123", AttachmentCode = 123 });
             
            var fileBytes = new byte[] { 1, 2, 3 };
            _mediator.Setup(m => m.Send(It.IsAny<GetFileQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(fileBytes);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(fileBytes, result);
        }
    }
}
