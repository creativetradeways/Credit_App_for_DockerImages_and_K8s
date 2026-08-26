using Moq;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Repositories.Base;
using CREDIT.Core.Repositories.Users;
using CREDIT.Core.Repositories.Providers;

namespace CREDIT.PersonalLoan.Application.Tests.Mock
{
    internal class MockIProvider
    {
        public static Mock<IProviderRepository> GetMock()
        {
            var mock = new Mock<IProviderRepository>();
            var lst_data = new List<Provider>()
            {
              new Provider{Id = 1, NameEn = "provider", NameAr = "شركة تامين" }
            };

            mock.Setup(m => m.GetById(It.IsAny<long>(), CancellationToken.None)).
                ReturnsAsync((long id, CancellationToken token) => lst_data.FirstOrDefault(o => o.Id == id));

            return mock;
        }
    }
}