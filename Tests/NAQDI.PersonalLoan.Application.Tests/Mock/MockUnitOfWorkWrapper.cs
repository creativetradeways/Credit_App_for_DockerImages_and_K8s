using Moq;
using CREDIT.Core.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.PersonalLoan.Application.Tests.Mock
{
    internal class MockUnitOfWorkWrapper
    {
        public static Mock<IUnitOfWork> GetMock()
        {
            var mock = new Mock<IUnitOfWork>();
            mock.Setup(m => m.InitInquiry).Returns(() => MockIInitInquiry.GetMock().Object);
            mock.Setup(m => m.User).Returns(() => MockIUser.GetMock().Object);
            mock.Setup(m => m.InquiryRequest).Returns(() => MockIInquiryRequest.GetMock().Object);
            mock.Setup(m => m.ApprovementQueue).Returns(() => MockIApprovementQueue.GetMock().Object);
            mock.Setup(m => m.FundingResponse).Returns(() => MockIFundingResponse.GetMock().Object);
            mock.Setup(m => m.FundingResponseAttachment).Returns(() => MockIFundingResponseAttachment.GetMock().Object);
            mock.Setup(m => m.UserIban).Returns(() => MockIUserIban.GetMock().Object);
            mock.Setup(m => m.Provider).Returns(() => MockIProvider.GetMock().Object);
            mock.Setup(m => m.FundingRequest).Returns(() => MockIFundingRequest.GetMock().Object);
            mock.Setup(m => m.InitialFundingRequest).Returns(() => MockIInitialFundingRequest.GetMock().Object);
            

            mock.Setup(u => u.CompleteAsync(It.IsAny<CancellationToken>()))
           .ReturnsAsync(1);

            // Setup the mock
            return mock;
        }
    }
}
