using Moq;
using CREDIT.Auth.Core.Entities.Complains;
using CREDIT.Auth.Core.Entities.Profile;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Auth.Core.Repositories.Base;
using CREDIT.Auth.Core.Repositories.Notification;
using CREDIT.Auth.Core.Repositories.Ticket;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Auth.Core.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Test.Mock
{
    internal class MockAuthUnitOfWorkWrapper
    {
        public static Mock<IUnitOfWork> GetMock()
        {
            var mock = new Mock<IUnitOfWork>();
            mock.Setup(m => m.UserOTP).Returns(() => MockIUserOTPRepository.GetMock().Object);
            mock.Setup(m => m.UserSession).Returns(() => MockIUserSessionRepository.GetMock().Object);
            mock.Setup(m => m.Notification).Returns(() => MockINotificationRepository.GetMock().Object);
            mock.Setup(m => m.UserPassword).Returns(() => MockIUserPasswordRepository.GetMock().Object);
            mock.Setup(m => m.Complain).Returns(() => MockIComplainRepository.GetMock().Object);

            mock.Setup(m => m.UserTickets).Returns(() => MockIUserTicketRepository.GetMock().Object);
            mock.Setup(m => m.ticketType).Returns(() => MockITicketTypeRepository.GetMock().Object);
            mock.Setup(m => m.Device).Returns(() =>  MockIDeviceRepository.GetMock().Object);

          
            mock.Setup(u => u.CompleteAsync(It.IsAny<CancellationToken>()))
           .ReturnsAsync(1);

            // Setup the mock
            return mock;
        }
    }
}
