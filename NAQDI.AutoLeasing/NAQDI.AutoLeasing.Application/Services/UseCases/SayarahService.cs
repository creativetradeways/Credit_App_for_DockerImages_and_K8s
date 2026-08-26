//using CREDIT.AutoLeasing.Application.Services.UseCases;
//using CREDIT.Core.UnitOfWork;
//using System;
//using System.Threading.Tasks;
//using CREDIT.Core.Enum;
//using CREDIT.Core.Inegration.Sayarah;
//using CREDIT.Core.Dto.Integraion.Sayarah;
//using CREDIT.Core.Dto.Integraion;
//using System.Collections.Generic;
//using CREDIT.Core.Entities.CREDIT.Vehicle;
//using System.Linq;
//using System.Net; 
//using CREDIT.Core.Global;
//using System.Threading;

//namespace CREDIT.AutoLeasing.Application.Services.UseCases
//{
//	public class SayarahService : ISayarahService
//	{
//		private readonly IUnitOfWork _unitOfWork;
//		private readonly GlobalInfo _globalInfo;
//		
//		private readonly ISayarahInegrationService _sayarahInegrationService;
//		public SayarahService(IUnitOfWork unitOfWork,
//			GlobalInfo globalInfo,
//			ISayarahInegrationService sayarahInegrationService,
//			IFileService fileService)
//		{
//			_unitOfWork = unitOfWork;
//			_globalInfo = globalInfo;
//			_sayarahInegrationService = sayarahInegrationService;
//			
//		}

//		public async Task<CarInformationResponseDto> UpdateSayarahQuotation(UpdateSayarahQuotationRequestDto model, CancellationToken token)
//        {
//            CarInformationResponseDto output = new CarInformationResponseDto();
//            var sayarahRequestDto = new CarInformationRequestDto
//            {
//                ReferenceId = model.ReferenceId,
//                VehicleMakerCode = model.VehicleMakerCode,
//                VehicleModelCode = model.VehicleModelCode,
//                VehicleModelYear = model.VehicleModelYear,
//                NewVehicle = model.NewVehicle
//            };
//            var sayarahRequest = Mapper.MapperObject.Mapper.Map<SayarahRequest>(sayarahRequestDto);
//            sayarahRequest.ExternalId = model.ExternalId;
//            sayarahRequest.ClientId = model.ClientId;
//            sayarahRequest.CreateDate = DateTime.Now;
//            sayarahRequest.CreateUser = _globalInfo.UserId;

//            await _unitOfWork.SayarahRequest.AddAsync(sayarahRequest,token);
//            await _unitOfWork.CompleteAsync(token);

//            //todo: f.k relation required between table SayarahRequest & inquiryRequest, it should be one SayarahRequest to many inquiryRequest

//            ServiceDto<CarInformationResponseDto> sayarahResponseDto = _sayarahInegrationService.GetCarInformationService(sayarahRequestDto, model.ExternalId, model.UserId, model.Channel, token);

//            if (sayarahResponseDto.ErrorCode != ServiceDto<CarInformationResponseDto>.ErrorCodes.Success)
//                throw new AppException(ExceptionEnum.FailedToGetVehicleData);

//            var sayarahResponse = Mapper.MapperObject.Mapper.Map<SayarahResponse>(sayarahResponseDto.Output);
//            sayarahResponse.SayarahRequestId = sayarahRequest.Id;
//            sayarahResponse.CreateDate = DateTime.Now;
//            sayarahResponse.CreateUser = _globalInfo.UserId;
//            sayarahResponse.CreateUserName = _globalInfo.UserName;
            
//            SetDataForVehicleDetail(sayarahResponse);
//            await _unitOfWork.SayarahResponse.AddAsync(sayarahResponse, token);
//            await _unitOfWork.CompleteAsync(token);

//            List<VehicleDetail> VehicleDetails = await _unitOfWork.VehicleDetail.GetVehicleDetailsListById(sayarahResponse.VehicleDetails.Select(x => x.VehicleId),token);
//            output.VehicleDetails = Mapper.MapperObject.Mapper.Map<List<VehicleDetailDto>>(VehicleDetails);

//            return output;
//        }

//        private void SetDataForVehicleDetail(SayarahResponse sayarahResponse)
//        {
//            foreach (var v in sayarahResponse.VehicleDetails)
//            {
//                v.CreateDate = DateTime.Now;
//                v.CreateUser = _globalInfo.UserId;
//                v.CreateUserName = _globalInfo.UserName;
//                foreach (var s in v.VehicleSpecifications)
//                {
//                    s.CreateDate = DateTime.Now;
//                    s.CreateUser = _globalInfo.UserId;
//                    s.CreateUserName = _globalInfo.UserName;
//                }
//                if (!string.IsNullOrEmpty(v.VehiclePicture))
//                {
//                    using (var webClient = new WebClient())
//                    {
//                        var file = webClient.DownloadData(v.VehiclePicture);
//                        v.VehiclePicture = _mediator.UploadFile(file, "VehiclePicture_" + DateTime.Now.Ticks + ".png");
//                    }
//                }
//                if (!string.IsNullOrEmpty(v.VehicleMakerLogo))
//                {
//                    using (var webClient = new WebClient())
//                    {
//                        var file = webClient.DownloadData(v.VehicleMakerLogo);
//                        v.VehicleMakerLogo = _mediator.UploadFile(file, "VehicleMakerLogo_" + DateTime.Now.Ticks + ".png");
//                    }
//                }
//            }
//        }
//    }
//}
