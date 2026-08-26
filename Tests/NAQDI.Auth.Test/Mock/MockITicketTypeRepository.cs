using Moq;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Entities.Complains;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Auth.Core.Repositories.Base;

namespace CREDIT.Auth.Test.Mock
{
    internal class MockITicketTypeRepository
    {
        public static Mock<IRepository<TicketType>> GetMock()
        {
            var mock = new Mock<IRepository<TicketType>>();
            var data = new List<TicketType>()
        {
               new TicketType() { Id = 1,
               Code=1,
               IsActive=true,
               NameAr="test",
               NameEn="test"
               }
        };
            mock.Setup(m => m.GetAllAsync(new PagingInputDto { PageNumber = 1, PageSize = 100 }, CancellationToken.None)).Returns(() => data);
            mock.Setup(m => m.GetByIdAsync(It.IsAny<int>(), CancellationToken.None)).Returns((int id) => data.FirstOrDefault(o => o.Id == id));
            mock.Setup(m => m.AddAsync(It.IsAny<TicketType>(), CancellationToken.None)).Callback(() => { return; });
            mock.Setup(m => m.DeleteAsync(It.IsAny<TicketType>())).Callback(() => { return; });
            return mock;
        }
    }




}
