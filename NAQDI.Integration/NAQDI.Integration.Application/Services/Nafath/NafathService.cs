using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore.Internal;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Nafath;
using CREDIT.Integration.Core.Dto.Integeration.Simah.InPut;
using CREDIT.Integration.Core.Dto.Integeration.Simah.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Dto.Nafath.Input;
using CREDIT.Integration.Core.Dto.Nafath.Output;
using CREDIT.Integration.Core.Entities.Integeration.Nafath;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using CREDIT.Integration.Core.Entities.Logging;
using CREDIT.Integration.Core.Enum;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Infrastructure.Integration.Elm;
using CREDIT.Integration.Infrastructure.Service;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using CREDIT.Integration.Core.Inegration;
using CREDIT.Integration.Application.Services.Nafath.Queries.RetriveRequestStatus;
using CREDIT.Integration.Application.Services.Interfaces;

namespace CREDIT.Integration.Application.Services.Nafath
{
    public class NafathService : INafathService
    {
        private readonly INafathWebClient _nafathWebClient;
        public readonly IMediator _mediator;
        private readonly IUtilities _utilities;
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public NafathService(
            INafathWebClient nafathWebClient,
            IUnitOfWork unitOfWork,
            IMediator mediator,
            IUtilities utilities,
            GlobalInfo globalInfo,
            AppSettingsConfiguration settings)
        {
            _nafathWebClient = nafathWebClient;
            _mediator = mediator;

            _utilities = utilities;
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _settings = settings;
        } 

      public async Task<List<BaseOutput<RetriveRequestStatusResponseModel>>> GetStatusOfPendingNafathRequests(CancellationToken token)
        {
            Serilog.Log.Information("Nafath GetPendingStatus started");
            List<NafathRequest> pendingRequests = await _unitOfWork.NafathRequest.GetAllPending(token);

            //Serilog.Log.Information($"Nafath GetPendingStatus {pendingRequests}");

            var results = new List<BaseOutput<RetriveRequestStatusResponseModel>>();

            foreach (var item in pendingRequests)
            {
                var model = new NafathRequestInput
                {
                    TransId = item.TransId,
                    ClientId = item.NationalId
                };

                var output = await _mediator.Send(new RetriveNafathRequestStatusQuery(model), token);
                results.Add(output);
            }

            return results;
        }
    }
}