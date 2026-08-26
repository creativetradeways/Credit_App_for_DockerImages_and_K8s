using Moq;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Repositories.Base;

namespace CREDIT.PersonalLoan.Application.Tests.Mock
{
    internal class MockIInitInquiry
    {
        public static Mock<IRepository<InitInquiry>> GetMock()
        {
            var mock = new Mock<IRepository<InitInquiry>>();
            var lst_initInquiry = new List<InitInquiry>()
            {
              InitInquiry.CreateInquiry("test","1234567890",1,"e@yopmail.com")
            };

            //mock.Setup(m => m.GetAllAsync(new PagingInputDto { PageNumber = 1, PageSize = 100 }, CancellationToken.None)).Returns(() => lst_initInquiry);
            //mock.Setup(m => m.GetByIdAsync(It.IsAny<int>(), CancellationToken.None)).Returns((int id) => lst_initInquiry.FirstOrDefault(o => o.Id == id));
            //mock.Setup(m => m.AddAsync(It.IsAny<UserOTP>(), CancellationToken.None)).Callback(() => { return; });
            //mock.Setup(m => m.DeleteAsync(It.IsAny<UserOTP>())).Callback(() => { return; });
            return mock;
        }
    }

}
