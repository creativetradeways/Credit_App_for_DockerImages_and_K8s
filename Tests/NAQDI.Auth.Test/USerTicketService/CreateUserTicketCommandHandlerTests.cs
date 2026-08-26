using Moq;
using CREDIT.Auth.Application.Services.Ticket.Queries.CreateUserTicket;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.Repositories.Base;
using CREDIT.Auth.Core.Repositories.Ticket;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Test.Mock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Test.USerTicketService
{
    public class CreateUserTicketCommandHandlerTests
    {
        [Fact]
        public async Task Handle_UserNotFound_ThrowsAppException()
        {
            // Arrange
            var mockUnitOfWork = MockAuthUnitOfWorkWrapper.GetMock();
            var mockGlobalInfo = new Mock<GlobalInfo>();
            var mockUserManager = new Mock<IApplicationUserManager>();

            mockGlobalInfo.SetupGet(g => g.UserId).Returns("470589a3-e07c-4ff5-b40d-5a4dbafb9eb7");
            mockUserManager.Setup(m => m.GetUserByIdAsync(It.IsAny<string>()));

            var handler = new CreateUserTicketCommandHandler(mockUnitOfWork.Object, mockGlobalInfo.Object, mockUserManager.Object);
            var command = new CreateUserTicketCommand(new Core.Dto.Tickets.CreateUserTicketInputDto
            { UserDescription = "Test Description", TicketTypeId = 1 });

            // Act & Assert
            await Assert.ThrowsAsync<AppException>(() => handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task AddsUserTicketTestMethod()
        {
            // Arrange
            var mockUnitOfWork = MockAuthUnitOfWorkWrapper.GetMock();
            var mockGlobalInfo = new Mock<GlobalInfo>();
            var mockUserManager = new Mock<IApplicationUserManager>();

            var testUser = new ApplicationUser<string> { Id = "470589a3-e07c-4ff5-b40d-5a4dbafb9eb7", UserName = "testUser" };
            mockGlobalInfo.SetupGet(g => g.UserId).Returns("470589a3-e07c-4ff5-b40d-5a4dbafb9eb7");
            mockUserManager.Setup(m => m.GetUserByIdAsync(It.IsAny<string>())).ReturnsAsync(testUser);

            var mockUserTicketRepository = new Mock<IUserTicketRepository>();
            mockUnitOfWork.SetupGet(u => u.UserTickets).Returns(mockUserTicketRepository.Object);

            var handler = new CreateUserTicketCommandHandler(mockUnitOfWork.Object, mockGlobalInfo.Object, mockUserManager.Object);
            var command = new CreateUserTicketCommand(new Core.Dto.Tickets.CreateUserTicketInputDto { UserDescription = "Test Description", TicketTypeId = 1 });

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.Status);
            mockUserTicketRepository.Verify(r => r.AddAsync(It.IsAny<UserTicket>(), It.IsAny<CancellationToken>()), Times.Once);
            mockUnitOfWork.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
