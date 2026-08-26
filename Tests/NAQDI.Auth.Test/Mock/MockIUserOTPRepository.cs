using Moq;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Repositories.User;

namespace CREDIT.Auth.Test.Mock
{
    internal class MockIUserOTPRepository
    {
        public static Mock<IUserOTPRepository> GetMock()
        {
            var mock = new Mock<IUserOTPRepository>();
            var otps = new List<UserOTP>()
        {
              UserOTP.CreateCreditUserOTP("test","1234567890","966564249296","e@yopmail.com","1234",10)
        };
            //mock.Setup(m => m.GetAllAsync(new PagingInputDto { PageNumber = 1, PageSize = 100 }, CancellationToken.None)).Returns(() => (otps, 1));
            //mock.Setup(m => m.GetByIdAsync(It.IsAny<int>(), CancellationToken.None)).Returns((int id) => otps.FirstOrDefault(o => o.Id == id));
            mock.Setup(m => m.AddAsync(It.IsAny<UserOTP>(), CancellationToken.None));
            mock.Setup(m => m.DeleteAsync(It.IsAny<UserOTP>())).Callback(() => { return; });
            return mock;
        }
    }

}
