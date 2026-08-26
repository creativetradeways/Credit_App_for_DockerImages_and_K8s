
namespace CREDIT.PersonalLoan.Application.Tests.MockIntegrationUnitOfWork
{
    internal class MockIntegrationUOWWrapper
    {
        public static Mock<CREDIT.Integration.Core.UnitOfWork.IUnitOfWork> GetMock()
        {
            var mock = new Mock<CREDIT.Integration.Core.UnitOfWork.IUnitOfWork>();
            
            mock.Setup(m => m.SimahClient).Returns(() => MockISimahClient.GetMock().Object);
            


            mock.Setup(u => u.CompleteAsync(It.IsAny<CancellationToken>()))
           .ReturnsAsync(1);

            // Setup the mock
            return mock;
        }
    }
}
