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
    internal class MockIFundingResponse
    {
        public static Mock<IFundingResponseRepository> GetMock()
        {
            var mock = new Mock<IFundingResponseRepository>();
            var lst_data = new List<FundingResponse>()
            {
              new FundingResponse{ReferenceId = "123", FundingRequestId = 123, Id= 123, CreateUser = "123", ProviderId = 1, ProviderName = "ProviderName"},
              new FundingResponse{ReferenceId = "NotFoundUser", FundingRequestId = 123, Id= 123, CreateUser = "NotFound"}

            };

            mock.Setup(m => m.GetFunding(It.IsAny<string>(), It.IsAny<int>(), CancellationToken.None)).
                ReturnsAsync((string refId, int productId, CancellationToken token) => 
                lst_data.Where(x=> x.ReferenceId == refId).FirstOrDefault());

            mock.Setup(u => u.GetAllFundingByUserIdAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).
                ReturnsAsync((string userId, int productId, CancellationToken token) => 
                lst_data.Where(x => x.CreateUser == userId).ToList());

            //mock.Setup(m => m.GetByIdAsync(It.IsAny<int>(), CancellationToken.None)).Returns((int id) => lst_initInquiry.FirstOrDefault(o => o.Id == id));
            //mock.Setup(m => m.AddAsync(It.IsAny<UserOTP>(), CancellationToken.None)).Callback(() => { return; });
            //mock.Setup(m => m.DeleteAsync(It.IsAny<UserOTP>())).Callback(() => { return; });
            return mock;
        }
    }

}
