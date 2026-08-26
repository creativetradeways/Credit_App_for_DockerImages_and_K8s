using MediatR;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.PersonalLoan.Application.Services.Profile.Queries.GetActiveUserFundingRequest;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Profile.Output;

namespace CREDIT.PersonalLoan.Application.Services.Profile.Queries.GetUserInfo
{
    public class GetUserInfoHandler : IRequestHandler<GetUserInfoQuery, GetUserInfoOutputDto>
    {
        private readonly CREDIT.Integration.Core.UnitOfWork.IUnitOfWork _unitOfWorkIntg;
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        public GetUserInfoHandler( IUnitOfWork unitOfWork, GlobalInfo globalInfo,
            CREDIT.Integration.Core.UnitOfWork.IUnitOfWork unitOfWorkIntg)
        {
            this._unitOfWork = unitOfWork;
            this._globalInfo = globalInfo;
            this._unitOfWorkIntg = unitOfWorkIntg;
        }
        public async Task<GetUserInfoOutputDto> Handle(GetUserInfoQuery request, CancellationToken token)
        {
            var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
            if (user == null)
                throw new AppException(Core.Enum.ExceptionEnum.UserNotFound);

            var yakeenClient = await _unitOfWorkIntg.YakeenClient.GetLatestYakeenClient(user.ClientId, token);
            GetUserInfoOutputDto getUserInfo = new GetUserInfoOutputDto
            {
                UserMail = user.Email,
                UserName = yakeenClient is null ? string.Empty : yakeenClient?.FirstNameT + " " + yakeenClient?.FatherNameT,
                UserPhone = user?.PhoneNumber?.Substring(4, 8),
            };
            return getUserInfo;
        }
    }
}
