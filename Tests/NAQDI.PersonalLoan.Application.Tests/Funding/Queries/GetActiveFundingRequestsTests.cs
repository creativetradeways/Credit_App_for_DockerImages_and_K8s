using AutoMapper;
using CREDIT.Application.DTO.Dto.Profile.Output;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Users;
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
    public class GetActiveFundingRequestsTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWork;
        private readonly Mock<GlobalInfo> _globalInfo;
        private readonly GetActiveFundingRequestsCommandHandler _handler;
        GetActiveFundingRequestsCommand _command = new GetActiveFundingRequestsCommand(1);

        public GetActiveFundingRequestsTests()
        {
            _unitOfWork = MockUnitOfWorkWrapper.GetMock();
            _globalInfo = new Mock<GlobalInfo>();
            GlobalInfo.SetLang("en");

            _handler = new GetActiveFundingRequestsCommandHandler(
                _unitOfWork.Object,
                _globalInfo.Object);
        }

        [Fact]
        public async Task UserNotFound_ThrowsAppException()
        {
            // Arrange
            _globalInfo.Setup(g => g.UserId).Returns("notFoundId");

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => _handler.Handle(_command, CancellationToken.None));
        }

        [Fact]
        public async Task Success_ReturnsFundingRequests()
        {
            // Arrange
            _globalInfo.Setup(g => g.UserId).Returns("123");

            // Act
            var result = await _handler.Handle(_command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("123", result[0].ReferenceId);
        }
    }
}
