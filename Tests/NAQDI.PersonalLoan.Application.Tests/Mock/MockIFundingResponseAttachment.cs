using Moq;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Repositories.User;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Repositories.Base;
using CREDIT.Core.Repositories.Funding;

namespace CREDIT.PersonalLoan.Application.Tests.Mock
{
    internal class MockIFundingResponseAttachment
    {
        public static Mock<IFundingResponseAttachmentRepository> GetMock()
        {
            var mock = new Mock<IFundingResponseAttachmentRepository>();
            var lst_data = new List<FundingResponseAttachment>()
            {
              new FundingResponseAttachment{Id = 123, FundingResponseId = 123, AttachmentCode = 123}
            };

            mock.Setup(u => u.GetFirstOrDefault(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((long fundingResId, long code, CancellationToken token)=> 
                lst_data.Where(x => x.FundingResponseId == fundingResId && x.AttachmentCode == code).FirstOrDefault());
            //mock.Setup(m => m.GetByIdAsync(It.IsAny<int>(), CancellationToken.None)).Returns((int id) => lst_initInquiry.FirstOrDefault(o => o.Id == id));
            //mock.Setup(m => m.AddAsync(It.IsAny<UserOTP>(), CancellationToken.None)).Callback(() => { return; });
            //mock.Setup(m => m.DeleteAsync(It.IsAny<UserOTP>())).Callback(() => { return; });
            return mock;
        }
    }
}
