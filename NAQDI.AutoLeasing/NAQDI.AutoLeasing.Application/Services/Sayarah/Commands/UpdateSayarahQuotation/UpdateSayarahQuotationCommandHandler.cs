using MediatR;
using CREDIT.Application.DTO.Dto.Providers.Output;
using CREDIT.AutoLeasing.Application.Services.UseCases;
using CREDIT.Core.Dto.Integraion;
using CREDIT.Core.Dto.Integraion.Sayarah;
using CREDIT.Core.Entities.CREDIT.Vehicle;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Global;
using CREDIT.Core.Inegration.Sayarah;
using CREDIT.Core.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
using CREDIT.Infrastructure.File.UploadFileByte;

namespace CREDIT.AutoLeasing.Application.Services.Sayarah.Commands.UpdateSayarahQuotation
{
    public class UpdateSayarahQuotationCommandHandler : IRequestHandler<UpdateSayarahQuotationCommand, CarInformationResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly IMediator _mediator;

        private readonly ISayarahInegrationService _sayarahInegrationService;
        public UpdateSayarahQuotationCommandHandler(IUnitOfWork unitOfWork,
            GlobalInfo globalInfo,
            ISayarahInegrationService sayarahInegrationService,
            IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _sayarahInegrationService = sayarahInegrationService;
            _mediator = mediator;
        }

        public async Task<CarInformationResponseDto> Handle(UpdateSayarahQuotationCommand request, CancellationToken token)
        {
            CarInformationResponseDto output = new CarInformationResponseDto();
            var sayarahRequestDto = new CarInformationRequestDto
            {
                ReferenceId = request.model.ReferenceId,
                VehicleMakerCode = request.model.VehicleMakerCode,
                VehicleModelCode = request.model.VehicleModelCode,
                VehicleModelYear = request.model.VehicleModelYear,
                NewVehicle = request.model.NewVehicle
            };
            var sayarahRequest = Mapper.MapperObject.Mapper.Map<SayarahRequest>(sayarahRequestDto);
            sayarahRequest.ExternalId = request.model.ExternalId;
            sayarahRequest.ClientId = request.model.ClientId;
            sayarahRequest.CreateDate = DateTime.Now;
            sayarahRequest.CreateUser = _globalInfo.UserId;

            await _unitOfWork.SayarahRequest.AddAsync(sayarahRequest, token);
            await _unitOfWork.CompleteAsync(token);

            //todo: f.k relation required between table SayarahRequest & inquiryRequest, it should be one SayarahRequest to many inquiryRequest

            ServiceDto<CarInformationResponseDto> sayarahResponseDto = _sayarahInegrationService.GetCarInformationService(sayarahRequestDto, request.model.ExternalId, 
                request.model.UserId, request.model.Channel, token);

            if (sayarahResponseDto.ErrorCode != ServiceDto<CarInformationResponseDto>.ErrorCodes.Success)
                throw new AppException(ExceptionEnum.FailedToGetVehicleData);

            var sayarahResponse = Mapper.MapperObject.Mapper.Map<SayarahResponse>(sayarahResponseDto.Output);
            sayarahResponse.SayarahRequestId = sayarahRequest.Id;
            sayarahResponse.CreateDate = DateTime.Now;
            sayarahResponse.CreateUser = _globalInfo.UserId;
            sayarahResponse.CreateUserName = _globalInfo.UserName;

            SetDataForVehicleDetail(sayarahResponse);
            await _unitOfWork.SayarahResponse.AddAsync(sayarahResponse, token);
            await _unitOfWork.CompleteAsync(token);

            List<VehicleDetail> VehicleDetails = await _unitOfWork.VehicleDetail.GetVehicleDetailsListById(sayarahResponse.VehicleDetails.Select(x => x.VehicleId), token);
            output.VehicleDetails = Mapper.MapperObject.Mapper.Map<List<VehicleDetailDto>>(VehicleDetails);

            return output;
        }

        private void SetDataForVehicleDetail(SayarahResponse sayarahResponse)
        {
            foreach (var v in sayarahResponse.VehicleDetails)
            {
                v.CreateDate = DateTime.Now;
                v.CreateUser = _globalInfo.UserId;
                v.CreateUserName = _globalInfo.UserName;
                foreach (var s in v.VehicleSpecifications)
                {
                    s.CreateDate = DateTime.Now;
                    s.CreateUser = _globalInfo.UserId;
                    s.CreateUserName = _globalInfo.UserName;
                }
                if (!string.IsNullOrEmpty(v.VehiclePicture))
                {
                    using (var webClient = new WebClient())
                    {
                        var file = webClient.DownloadData(v.VehiclePicture);
                        v.VehiclePicture =  _mediator.Send(new UploadFileByteCommand(file, "VehiclePicture_" + DateTime.Now.Ticks + ".png")).Result;
                    }
                }
                if (!string.IsNullOrEmpty(v.VehicleMakerLogo))
                {
                    using (var webClient = new WebClient())
                    {
                        var file = webClient.DownloadData(v.VehicleMakerLogo);
                        v.VehicleMakerLogo = _mediator.Send(new UploadFileByteCommand(file, "VehicleMakerLogo_" + DateTime.Now.Ticks + ".png")).Result;
                    }
                }
            }
        }
    }
}
