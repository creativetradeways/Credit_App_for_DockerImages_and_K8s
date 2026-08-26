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
    internal class MockIUserIban
    {
        public static Mock<IFundingIbanRepository> GetMock()
        {
            var mock = new Mock<IFundingIbanRepository>();
            var lst_data = new List<FundingIban>()
            {
              new FundingIban{ExternalId = "123", ProviderId = 1, Iban = "1" }
            };

            mock.Setup(m => m.GetUserIban(It.IsAny<string>(), It.IsAny<long>(), CancellationToken.None)).
                ReturnsAsync((string externalId, long providerId, CancellationToken token) => 
                lst_data.FirstOrDefault(o => o.ExternalId == externalId && o.ProviderId == providerId));

            return mock;
        }
    }
}