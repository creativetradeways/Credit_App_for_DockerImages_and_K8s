using Moq;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Repositories.User;

namespace CREDIT.Auth.Test.Mock
{
    internal class MockIUserPasswordRepository
    {
        public static Mock<IUserPasswordRepository> GetMock()
        {
            var mock = new Mock<IUserPasswordRepository>();
            var data = new List<UserPassword>()
        {
               new UserPassword() { Id = 1,
               CreatedDate= DateTime.Now,
               Password ="test",
               UserId = "test"}
        };
            mock.Setup(m => m.GetAllAsync(new PagingInputDto { PageNumber = 1, PageSize = 100 }, CancellationToken.None)).Returns(() => data);
            mock.Setup(m => m.GetByIdAsync(It.IsAny<int>(), CancellationToken.None)).Returns((int id) => data.FirstOrDefault(o => o.Id == id));
            mock.Setup(m => m.AddAsync(It.IsAny<UserPassword>(), CancellationToken.None)).Callback(() => { return; });
            mock.Setup(m => m.DeleteAsync(It.IsAny<UserPassword>())).Callback(() => { return; });
            return mock;
        }
    }


}
