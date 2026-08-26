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
    internal class MockIFundingRequest
    {
        public static Mock<IFundingRequestRepository> GetMock()
        {
            var mock = new Mock<IFundingRequestRepository>();

            var obj1 = new FundingRequest { ClientId = "123", ExternalId = "123", Id = 123, CreateUser = "123" };
            obj1.SetPersonalLoanData(1, 1, "123", "userName", true);
            var lst_data = new List<FundingRequest>()
            {
              obj1
            };

            mock.Setup(m => m.GetFirstOrDefault(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), CancellationToken.None)).
                ReturnsAsync((string externalId, string clientId, int productTypeId, CancellationToken token) => 
                lst_data.Where(x=> x.ExternalId == externalId && x.ClientId == clientId && x.ProductTypeId == productTypeId).FirstOrDefault());

            return mock;
        }
    }

}
