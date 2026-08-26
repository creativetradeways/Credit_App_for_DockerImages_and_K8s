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

namespace CREDIT.AutoLeasing.Application.Services.SayarahInegration.Commands.GetCarInformationService
{
    public class GetCarInformationServiceCommandHandler : IRequestHandler<GetCarInformationServiceCommand >
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo; 
        private readonly ISayarahInegrationService _sayarahInegrationService;
        public GetCarInformationServiceCommandHandler(IUnitOfWork unitOfWork,
            GlobalInfo globalInfo,
            ISayarahInegrationService sayarahInegrationService )
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _sayarahInegrationService = sayarahInegrationService;
         
        }

        public async Task Handle(GetCarInformationServiceCommand request, CancellationToken token)
        {
            
        }
    }
}
