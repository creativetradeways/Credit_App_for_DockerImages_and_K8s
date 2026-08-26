using Moq;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Entities.Complains;
using CREDIT.Auth.Core.Repositories.Base;

namespace CREDIT.Auth.Test.Mock
{
    internal class MockIComplainRepository
    {
        public static Mock<IRepository<Complain>> GetMock()
        {
            var mock = new Mock<IRepository<Complain>>();
            var data = new List<Complain>()
        {
               new Complain() { Id = 1,
               CreateDate = DateTime.Now,
               CreateUserName = "test",
               Email="test@yopmail.com",
               Name ="test",
               Phone="0584561230",
               ProductType = 1,
               Text ="Test MEssage"

               }
        };
            mock.Setup(m => m.GetAllAsync(new PagingInputDto { PageNumber = 1, PageSize = 100 }, CancellationToken.None)).Returns(() => data);
            mock.Setup(m => m.GetByIdAsync(It.IsAny<int>(), CancellationToken.None)).Returns((int id) => data.FirstOrDefault(o => o.Id == id));
            mock.Setup(m => m.AddAsync(It.IsAny<Complain>(), CancellationToken.None)).Callback(() => { return; });
            mock.Setup(m => m.DeleteAsync(It.IsAny<Complain>())).Callback(() => { return; });
            return mock;
        }
    }




}
