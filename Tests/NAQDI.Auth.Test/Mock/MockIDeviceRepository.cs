using Moq;
using CREDIT.Auth.Core.Dto.IDto;
using CREDIT.Auth.Core.Entities.Complains;
using CREDIT.Auth.Core.Entities.Profile;
using CREDIT.Auth.Core.Repositories.Base;

namespace CREDIT.Auth.Test.Mock
{
    internal class MockIDeviceRepository
    {
        public static Mock<IRepository<Device>> GetMock()
        {
            var mock = new Mock<IRepository<Device>>();
            var data = new List<Device>()
        {
               new Device() { Id = 1,
               CreateDate = DateTime.Now,
               CreateUserName = "test",
               Brand="test",
               Browser="test",
               DeviceId="test",
               DeviceName="test",
               MobileChannel="test",
               MobileDeviceModelUniqueNumber="test",
               CreateUser="test",
               Model="test",
               MobileVersion="test",
               MobileDeviceType="test",
               OperatingSystem="test",
               OperatingSystemBrief="test",
               UserAgent="test",
               }
        };
            mock.Setup(m => m.GetAllAsync(new PagingInputDto { PageNumber = 1, PageSize = 100 }, CancellationToken.None)).Returns(() => data);
            mock.Setup(m => m.GetByIdAsync(It.IsAny<int>(), CancellationToken.None)).Returns((int id) => data.FirstOrDefault(o => o.Id == id));
            mock.Setup(m => m.AddAsync(It.IsAny<Device>(), CancellationToken.None)).Callback(() => { return; });
            mock.Setup(m => m.DeleteAsync(It.IsAny<Device>())).Callback(() => { return; });
            return mock;
        }
    }




}
