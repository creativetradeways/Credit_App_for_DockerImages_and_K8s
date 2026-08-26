using Moq;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Enum;
using CREDIT.Core.Repositories.Approval;
using CREDIT.Core.Repositories.Base;

namespace CREDIT.PersonalLoan.Application.Tests.Mock
{
    internal class MockIApprovementQueue
    {
        public static Mock<IApprovementQueueRepository> GetMock()
        {
            var mock = new Mock<IApprovementQueueRepository>();

            var record1 = new ApprovementQueue();
            record1.SetCreationData((int)ProductTypeEnum.PersonalLoan, "", "", "", 0);
            record1.ProductType = new ProductType { Id = (int)ProductTypeEnum.PersonalLoan, NameEn = "PersonalLoan", NameAr = "قرض شخصي" };
            var lst_data = new List<ApprovementQueue>()
            {
              record1
            };

            mock.Setup(m => m.GetActiveFundings(It.IsAny<string>(), It.IsAny<int>(), CancellationToken.None)).ReturnsAsync(() => lst_data);
            //mock.Setup(m => m.GetByIdAsync(It.IsAny<int>(), CancellationToken.None)).Returns((int id) => lst_initInquiry.FirstOrDefault(o => o.Id == id));
            //mock.Setup(m => m.AddAsync(It.IsAny<UserOTP>(), CancellationToken.None)).Callback(() => { return; });
            //mock.Setup(m => m.DeleteAsync(It.IsAny<UserOTP>())).Callback(() => { return; });
            return mock;
        }
    }

}
