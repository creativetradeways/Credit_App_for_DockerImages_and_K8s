using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Entities.Integeration.Elm;
using CREDIT.Integration.Core.Inegration.Elm;
using Newtonsoft.Json;
using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.InPut;
using CREDIT.Integration.Core.Global;
using MediatR;
using CREDIT.Integration.Infrastructure.Service;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Entities.Logging;

namespace CREDIT.Integration.Application.Services.MobileVerification
{
    public class MobileVerificationService : IMobileVerificationService
    {
        private readonly IMobileVerificationWebClient _verificationWebClient;
        public readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUtilities _utilities;
        private readonly GlobalInfo _globalInfo;

        public MobileVerificationService(
             IMobileVerificationWebClient verificationWebClient,
              IMediator mediator,
             IUnitOfWork unitOfWork,
             IUtilities utilities,
             GlobalInfo globalInfo)
        {
            _verificationWebClient = verificationWebClient;
            _unitOfWork = unitOfWork;
            _utilities = utilities;
            _mediator = mediator;
            _globalInfo = globalInfo;
        }


        public async Task<BaseOutput<MobileVerificationOutPutDTO>> VerifyMobileNumber(MobileVerificationInPutDTO model, CancellationToken token)
        {
            var elmClient = await _unitOfWork.MobileVerificationClient.GetMobileVerificationClient(model.id, model.mobile, token);
            var output = new BaseOutput<MobileVerificationOutPutDTO>();
            if (elmClient is null)
            {
                var log = CreateMobileVerifyLog(model.id, model.mobile);
                var jsondmodel = JsonConvert.SerializeObject(model);
                log.Request = jsondmodel;
                MobileVerificationInPutDTO request = MobileVerificationInPutDTO.Create(
                mobile: model.mobile,
                id: model.id
                );
                output.Result = await _verificationWebClient.YakeenMobileVerification(request, token);
                if (output.Result != null)
                {
                    var data = Mapper.MapperObject.Mapper.Map<MobileVerificationClient>(output.Result);
                    await _unitOfWork.MobileVerificationClient.AddAsync(data, token);
                    await _unitOfWork.CompleteAsync(token);
                    log.ErrorCode = "Success";
                    output.ErrorCode = BaseOutput<MobileVerificationOutPutDTO>.ErrorCodes.Success;
                    log.Response = JsonConvert.SerializeObject(output);
                }
                else
                {
                    output.ErrorCode = BaseOutput<MobileVerificationOutPutDTO>.ErrorCodes.Failed;
                    output.ErrorDescription = "Mobile verification API call failed";
                    log.ErrorCode = "Failed";
                    log.ErrorDescription = output.ErrorDescription;
                    log.Response = JsonConvert.SerializeObject(output);
                }
                //await _unitOfWorkLog.MobileVerificationIntegration.AddAsync(log, token);
                // await _unitOfWorkLog.CompleteAsync(token);

                var logEvent = new IntegrationLogEvent
                {
                    Log = log
                };
                _mediator.Publish(logEvent, token);

            }
            else
            {
                output.Result = Mapper.MapperObject.Mapper.Map<MobileVerificationOutPutDTO>(elmClient);
                output.ErrorCode = BaseOutput<MobileVerificationOutPutDTO>.ErrorCodes.Success;
            }
            return output;

        }

        private MobileVerificationIntegration CreateMobileVerifyLog(string ClientId, string phoneNo)
        {
            var log = new MobileVerificationIntegration
            {
                ServerIP = _utilities.GetServerIP(),
                //Channel = request.Channel,
                ClientId = ClientId,
                CreateDate = DateTime.Now,
                Method = "VerifyMobileNo",
                UserAgent = _utilities.GetUserAgent(),
                CreateUser = _globalInfo.UserId,
                UserIP = _utilities.GetUserIP()
            };
            return log;
        }
    }
}
