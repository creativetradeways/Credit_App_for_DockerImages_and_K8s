using Moq;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Repositories.Base;
using CREDIT.Core.Repositories.Users;

namespace CREDIT.PersonalLoan.Application.Tests.Mock
{
    internal class MockIUser
    {
        public static Mock<IUserRepository> GetMock()
        {
            var mock = new Mock<IUserRepository>();
            var lst_users = new List<User>()
            {
              User.CreateTheUser("1", "", "e@yopmail.com", "", "1234567890", "2000-01-01", 1),
              User.CreateTheUser("123", "", "e@yopmail.com", "", "1234567890", "2000-01-01", 1)
            };

            mock.Setup(m => m.GetFirstOrDefault(It.IsAny<string>(), CancellationToken.None)).
                ReturnsAsync((string id, CancellationToken token) => lst_users.FirstOrDefault(o => o.Id == id));
            mock.Setup(m => m.GetByIdAsync(It.IsAny<string>(), CancellationToken.None)).
                ReturnsAsync((string id, CancellationToken token) => lst_users.FirstOrDefault(o => o.Id == id));

            //mock.Setup(m => m.AddAsync(It.IsAny<UserOTP>(), CancellationToken.None)).Callback(() => { return; });
            //mock.Setup(m => m.DeleteAsync(It.IsAny<UserOTP>())).Callback(() => { return; });
            return mock;
        }
    }
}