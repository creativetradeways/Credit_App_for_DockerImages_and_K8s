using Moq;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Repositories.User;

namespace CREDIT.Auth.Test.Mock
{
    internal class MockIUserSessionRepository
    {
        public static Mock<IUserSessionRepository> GetMock()
        {
            var mock = new Mock<IUserSessionRepository>();
            var sessions = new List<UserSession>()
        {
            new UserSession
            {
                Id = 1,
                CreatedDate= DateTime.Now,
                MacAddress ="test",
                DeviceName="test",
                SessionId = "test",
                UserAgent="test",
                UserId = "test",
                UserIP = "test" 
            }
        };
            mock.Setup(m => m.GetAllAsync(new PagingInputDto { PageNumber = 1, PageSize = 100 }, CancellationToken.None)).Returns(() => sessions);
            mock.Setup(m => m.GetByIdAsync(It.IsAny<int>(), CancellationToken.None)).Returns((int id) => sessions.FirstOrDefault(o => o.Id == id));
            mock.Setup(m => m.AddAsync(It.IsAny<UserSession>(), CancellationToken.None)).Callback(() => { return; });
            mock.Setup(m => m.DeleteAsync(It.IsAny<UserSession>())).Callback(() => { return; });
            return mock;
        }
    }
}
