using Moq;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Repositories.Base;
using CREDIT.Core.Repositories.Funding;
using System.Configuration.Provider;

namespace CREDIT.PersonalLoan.Application.Tests.Mock
{
    internal class MockIInitialFundingRequest
    {
        public static Mock<IInitialFundingRequestRepository> GetMock()
        {
            var mock = new Mock<IInitialFundingRequestRepository>();

            var obj1 = new InitialFundingRequest { ExternalId = "123", Id = 123, ProductTypeId = 1 };
            
            var lst_data = new List<InitialFundingRequest>()
            {
              obj1
            };

            mock.Setup(m => m.GetFirstOrDefault(It.IsAny<string>(), It.IsAny<int>(), CancellationToken.None)).
                ReturnsAsync((string externalId, int productTypeId, CancellationToken token) => 
                lst_data.Where(x=> x.ExternalId == externalId && x.ProductTypeId == productTypeId).FirstOrDefault());

            return mock;
        }
    }

}
