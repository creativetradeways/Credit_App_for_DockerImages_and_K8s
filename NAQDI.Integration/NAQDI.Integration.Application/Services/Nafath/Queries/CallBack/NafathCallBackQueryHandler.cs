using CREDIT.Integration.Core.Enum;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.Inegration;
using CREDIT.Integration.Core.UnitOfWork;
using MediatR;
using System.IdentityModel.Tokens.Jwt;


namespace CREDIT.Integration.Application.Services.Nafath.Queries.CallBack
{
    public class NafathCallBackQueryHandler : IRequestHandler<NafathCallBackQuery>

    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        public NafathCallBackQueryHandler(
            INafathWebClient nafathWebClient,
            IUnitOfWork unitOfWork,
            IMediator mediator,
            IUtilities utilities,
            GlobalInfo globalInfo)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
        }
        public async Task Handle(NafathCallBackQuery request, CancellationToken cancellationToken)
        {
            if (request?.request?.token == null)
                throw new AppException(ExceptionEnum.KeyNotValid);

            string token = request.request.token;
            string status = string.Empty;

            try
            {
                // Decode JWT (no validation)
                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(token);

                // Get "status" claim directly (case-insensitive)
                status = jwt.Claims
                    .FirstOrDefault(c =>
                        string.Equals(c.Type, "status", StringComparison.OrdinalIgnoreCase))
                    ?.Value;

                if (string.IsNullOrEmpty(status))
                    throw new AppException(ExceptionEnum.KeyNotValid);

                Serilog.Log.Information("Nafath CallBackStatus response: {Status}", status);

                // Fetch Nafath request
                var nafathClient = await _unitOfWork.NafathRequest
                    .GetNafathRequest(request.request.transId, cancellationToken);

                if (nafathClient == null)
                    throw new AppException(ExceptionEnum.YakeenClientNotFound);

                // Update entity
                nafathClient.Status = status;
                nafathClient.UpdateDate = DateTime.Now;
                nafathClient.UpdateUser = _globalInfo.UserId;

                // Persist changes
                await _unitOfWork.CompleteAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Error while handling Nafath callback");
                throw; // rethrow so upstream knows it failed
            }
        }


    }
}
