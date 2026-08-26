using Moq;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Repositories.Base;
using CREDIT.Core.Repositories.Inquiry;
using System.Linq;
using System.Collections;

namespace CREDIT.PersonalLoan.Application.Tests.Mock
{
    internal class MockIInquiryRequest
    {
        public static Mock<IInquiryRequestRepository> GetMock()
        {
            var mock = new Mock<IInquiryRequestRepository>();
            var lst_initInquiry = new List<InquiryRequest>()
            {
              new InquiryRequest{
                  ClientId = "123",
                  ExternalId = "123",
                  BasicMonthlySalary = 5000,
                  ClientDateOfBirth = "2000-01-01",
                  ClientIdExpiryDate ="2050-01-01",
                  ProductTypeId = 1,
                  FinancePeriod = 1,
              }
            };

            mock.Setup(m => m.GetFirstOrDefault(It.IsAny<string>(), It.IsAny<int>(), CancellationToken.None)).
                ReturnsAsync((string externalId, int productTypeId, CancellationToken token) => 
                lst_initInquiry.Where(x=> x.ExternalId == externalId && x.ProductTypeId == productTypeId).FirstOrDefault());
            
            mock.Setup(m => m.GetFirstOrDefault(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), CancellationToken.None)).
                ReturnsAsync((string externalId, string clientId, int productTypeId, CancellationToken token) =>
                lst_initInquiry.Where(x => x.ExternalId == externalId && x.ClientId == clientId && x.ProductTypeId == productTypeId).FirstOrDefault());
            
            mock.Setup(m => m.GetInquiryRequestByProductID(It.IsAny<int>(), It.IsAny<string>(), CancellationToken.None)).
                ReturnsAsync(() => lst_initInquiry[0]);
            
            //mock.Setup(m => m.GetByIdAsync(It.IsAny<int>(), CancellationToken.None)).Returns((int id) => lst_initInquiry.FirstOrDefault(o => o.Id == id));
            //mock.Setup(m => m.AddAsync(It.IsAny<UserOTP>(), CancellationToken.None)).Callback(() => { return; });
            //mock.Setup(m => m.DeleteAsync(It.IsAny<UserOTP>())).Callback(() => { return; });
            return mock;
        }
    }

}
