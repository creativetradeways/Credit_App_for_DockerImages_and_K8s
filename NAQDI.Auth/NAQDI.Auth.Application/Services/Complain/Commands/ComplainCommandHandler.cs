using MediatR;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Dto.Complains.Output;
using CREDIT.Auth.Core.Entities.Complains;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Core.Enum;
using CREDIT.Integration.Core.Enum;
using System.Threading;
using System.Threading.Tasks;
using AuthExceptionEnum = CREDIT.Auth.Core.Enum.AuthExceptionEnum;
using CREDIT.Auth.Core.Helpers;

namespace CREDIT.Auth.Application.Services.UserService.Queries.VerifyOtp
{


    public class ComplainCommandHandler : IRequestHandler<ComplainCommand, CreateComplainOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly AuthAppSettingsConfiguration _settings;
        private readonly IAuthEmailNotification _mailSender;

        public ComplainCommandHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo,
            AuthAppSettingsConfiguration settings, IAuthEmailNotification mailSender)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _settings = settings;
            _mailSender = mailSender;
        }


        public async Task<CreateComplainOutputDto> Handle(ComplainCommand request, CancellationToken token)
        {
            CreateComplainOutputDto output = new CreateComplainOutputDto();
            var complain = Mapper.MapperObject.Mapper.Map<Complain>(request.request);
            var model = CREDIT.Auth.Core.Dto.Email.Input.AuthSendEmailInputDto.Create(
                  Lang: GlobalInfo.lang,
                 UserId: _globalInfo?.UserId,
                 QuotationNo: "",
                 CreateionDate: "",
                 Status: "",
                 Type: ProductTypeEnum.PersonalLoan.ToString(),
                 Provider: "",
                 Method: EN_MailMethodsEnum.Complaint,
                 To: _settings.MailSettings.OperationTeamMail,
                 ClientId: _globalInfo?.ClientId,
                 ProductTypeId: request.request.ProductType,
                 Token: ""//,
                 //Message: ""
                );
            var res = await _mailSender.SendMailAsync(model, token);
            if (!res.IsSuccessStatusCode)
                throw new AppException(AuthExceptionEnum.SendMailFailed);

            await _unitOfWork.Complain.AddAsync(complain, token);
            await _unitOfWork.CompleteAsync(token);
            output.Status = true;
            return output;
        }
    }
}
