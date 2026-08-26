using Moq;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Entities.Integeration.Notification;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Repositories.Notification;

namespace CREDIT.Auth.Test.Mock
{
    internal class MockINotificationRepository
    {
        public static Mock<INotificationRepository> GetMock()
        {
            var mock = new Mock<INotificationRepository>();
            var notifications = new List<Notification>()
        {
             new Notification() {
             UserId = "test",
             CreateDate= DateTime.Now,
             CreateUserName= "test",
             Id = 1,
             InfoDesc= "test",
             InfoId= "test",
             Completed= true,
             IsNafath= true,
             IsPendding= true,
             IsRead= true,
             Message_Ar = "test",
             Message_En = "test"

             }
        };
            mock.Setup(m => m.GetAllAsync(new PagingInputDto { PageNumber = 1, PageSize = 100 }, CancellationToken.None)).Returns(() => notifications);
            mock.Setup(m => m.GetByIdAsync(It.IsAny<int>(), CancellationToken.None)).Returns((int id) => notifications.FirstOrDefault(o => o.Id == id));
            mock.Setup(m => m.AddAsync(It.IsAny<Notification>(), CancellationToken.None)).Callback(() => { return; });
            mock.Setup(m => m.DeleteAsync(It.IsAny<Notification>())).Callback(() => { return; });
            return mock;
        }
    }

}
