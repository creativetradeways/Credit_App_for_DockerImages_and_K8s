using MediatR;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.CreditCard.Application.Services.Profile.Queries.GetActiveUserFundingRequest;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Profile.Output;

namespace CREDIT.CreditCard.Application.Services.Profile.Queries.GetUserInfo
{ 
    public class GetUserInfoHandler : IRequestHandler<GetUserInfoQuery, GetUserInfoOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        public GetUserInfoHandler( IUnitOfWork unitOfWork, GlobalInfo globalInfo )
        {
            this._unitOfWork = unitOfWork;
            this._globalInfo = globalInfo;
        }
        public async Task<GetUserInfoOutputDto> Handle(GetUserInfoQuery request, CancellationToken token)
        {
            var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
            if (user == null)
                throw new AppException(Core.Enum.ExceptionEnum.UserNotFound);

            GetUserInfoOutputDto getUserInfo = new GetUserInfoOutputDto
            {
                UserMail = user.Email,
                UserName = user.UserName,
                UserPhone = user?.PhoneNumber?.Substring(4, 8),
            };
            return getUserInfo;
        }
    }
}
