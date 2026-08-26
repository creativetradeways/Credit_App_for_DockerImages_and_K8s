using MediatR;
using CREDIT.Auth.Application.Services.UseCases.DTO;
using CREDIT.Auth.Core.Entities.Profile;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.UnitOfWork;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.Devices.Queries
{


    public class GetUserDevicesQueryHandler : IRequestHandler<GetUserDevicesQuery, List<DeviceDTO>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        public GetUserDevicesQueryHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
        }


        public async Task<List<DeviceDTO>> Handle(GetUserDevicesQuery request, CancellationToken token)
        {

            var data = await _unitOfWork.Device.FindAsync(x => x.CreateUser == _globalInfo.UserId && x.IsDeleted == false, token);
            return MapDevices(data);
        }
        private static List<DeviceDTO> MapDevices(IList<Device> data)
        {
            return (from d in data
                    select new DeviceDTO
                    {
                        DeviceId = d.DeviceId,
                        DeviceName = GetDeviceName(d)
                    }).ToList();
        }
        private static string GetDeviceName(Device d)
        {
            return string.IsNullOrEmpty(d.MobileDeviceModelUniqueNumber) ?
                d.DeviceName + ". " + d.OperatingSystemBrief + ". " + d.Browser :
                d.MobileDeviceType + ". " + d.MobileChannel + ". " + d.MobileVersion;
        }
    }
}
