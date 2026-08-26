using CREDIT.Integration.Core.Entities.Integeration.Simah;
using CREDIT.Integration.Core.Repositories.Integration.Simah;

namespace CREDIT.PersonalLoan.Application.Tests.MockIntegrationUnitOfWork
{
    internal class MockISimahClient
    {
        public static Mock<ISimahClientRepository> GetMock()
        {
            var mock = new Mock<ISimahClientRepository>();

            var obj1 = new SimahClient { ClientId = "123", Id = 123, CreateUser = "123", IsExpired = false };            
            var lst_data = new List<SimahClient>()
            {
              obj1
            };

            mock.Setup(m => m.GetClientSimahReportByClientIdAsync(It.IsAny<string>(), CancellationToken.None)).
                ReturnsAsync((string clientId, CancellationToken token) => 
                lst_data.Where(x=> x.ClientId == clientId).FirstOrDefault());

            return mock;
        }
    }

}
