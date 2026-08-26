using MediatR;
using AutoMapper;
using Microsoft.EntityFrameworkCore.Internal;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Dto.Integeration.Nafath;
using CREDIT.Integration.Core.Dto.Integeration.Simah.InPut;
using CREDIT.Integration.Core.Dto.Integeration.Simah.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Dto.Nafath.Input;
using CREDIT.Integration.Core.Dto.Nafath.Output;
using CREDIT.Integration.Core.Entities.Integeration.Nafath;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using CREDIT.Integration.Core.Enum;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Infrastructure.Integration.Elm;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Threading;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Infrastructure.Service;
using CREDIT.Integration.Core.Inegration;
using CREDIT.Integration.Core.Entities.Logging;

namespace CREDIT.Integration.Application.Services.Nafath.Queries.RetriveRequestStatus
{
    public class GetRequestStatusFromDBQueryHandler : IRequestHandler<GetRequestStatusFromDBQuery, BaseOutput<RetriveRequestStatusResponseModel>>
    {
        private readonly IUtilities _utilities;
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        public GetRequestStatusFromDBQueryHandler(
            IUnitOfWork unitOfWork,
            IUtilities utilities,
            GlobalInfo globalInfo)
        {
            _utilities = utilities;
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
        }
        public async Task<BaseOutput<RetriveRequestStatusResponseModel>> Handle(GetRequestStatusFromDBQuery input, CancellationToken token)
        {
            var output = new BaseOutput<RetriveRequestStatusResponseModel>();
            string userId = _globalInfo.UserId;

            var nafathClient = await _unitOfWork.NafathRequest.GetNafathCompletedRequestByTransId(input.request.TransId, token);
            if (nafathClient == null)
                throw new AppException(ExceptionEnum.YakeenClientNotFound);

            output.Result = new RetriveRequestStatusResponseModel() { Status = nafathClient.Status, UserId = userId };
            output.ErrorCode = BaseOutput<RetriveRequestStatusResponseModel>.ErrorCodes.Success;
            output.ErrorDescription = "Success";
            return output;
        }
        private static void SetOutputAndLogError(NafathIntegration log, BaseOutput<RetriveRequestStatusResponseModel> output,
         string errorDescription, BaseOutput<RetriveRequestStatusResponseModel>.ErrorCodes errorCode)
        {
            Serilog.Log.Error($"Nafath GetPendingStatus error: {output.ErrorDescription}");

            output.ErrorCode = errorCode;
            output.ErrorDescription = "NotFound";
            log.ErrorCode = output.ErrorCode.ToString();
            log.ErrorDescription = output.ErrorDescription;
        }

        
    }
}
