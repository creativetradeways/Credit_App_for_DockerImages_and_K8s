using Moq;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Auth.Core.Repositories.Ticket;
using CREDIT.Auth.Core.Enum;

namespace CREDIT.Auth.Test.Mock
{
    internal class MockIUserTicketRepository
    {
        public static Mock<IUserTicketRepository> GetMock()
        {
            var mock = new Mock<IUserTicketRepository>();
            var data = new List<UserTicket>()
             {
                 UserTicket.Create(
                     "test desciption from code",
                     DateTime.Now,
                     "test user id by code",
                     "test user name by code",
                     1,
                     1,
                     1,
                     TicketSourceEnum.App,
                     TicketStatusEnum.Opened)
             };
            data[0].Id= 1;
            mock.Setup(m => m.GetAllAsync(new PagingInputDto { PageNumber = 1, PageSize = 100 }, CancellationToken.None)).Returns(() => data);
            mock.Setup(m => m.GetByIdAsync(It.IsAny<int>(), CancellationToken.None)).Returns((int id) => data.FirstOrDefault(o => o.Id == id));
            mock.Setup(m => m.AddAsync(It.IsAny<UserTicket>(), CancellationToken.None)).Callback(() => { return; });
            mock.Setup(m => m.DeleteAsync(It.IsAny<UserTicket>())).Callback(() => { return; });
            return mock;
        }
    }




}
