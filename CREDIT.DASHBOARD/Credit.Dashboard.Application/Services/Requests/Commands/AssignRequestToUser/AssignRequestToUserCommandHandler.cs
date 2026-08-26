using Credit.Dashboard.Application.Validators;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Core.Dto.Integraion.Email;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Notifications;
using CREDIT.Core.UnitOfWork;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;

namespace Credit.Dashboard.Application.Services.Requests.Commands
{
    public class AssignRequestToUserCommandHandler : IRequestHandler<AssignRequestToUserCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly IEmailNotification _emailSender;
        private readonly ApprovementQueueValidator _approvementQueueValidator;
        private readonly IMediator _mediator;
        private readonly IProviderUserManager _userManager;

        public AssignRequestToUserCommandHandler(IUnitOfWork unitOfWork,
            GlobalInfo globalInfo, 
            IEmailNotification emailSender, 
            ApprovementQueueValidator approvementQueueValidator, 
            IMediator mediator, 
            IProviderUserManager userManager)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _emailSender = emailSender;
            _approvementQueueValidator = approvementQueueValidator;
            _mediator = mediator;
            _userManager = userManager;
        }

        public async Task<bool> Handle(AssignRequestToUserCommand request, CancellationToken token)
        {
            try
            {

                var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);
                var selectedUser = await _userManager.GetProviderUserByUserId(request.request.UserID) ?? throw new AppException(ExceptionEnum.UserNotFound);

                var assignedrequest = await _unitOfWork.ApprovementRequestUser.GetAllAsync(token);

                if (request.request.ReferenceId == null)
                    throw new AppException(ExceptionEnum.ReferenceIdNotValid);

                var queueItem = await _unitOfWork.ApprovementQueue.GetFirstOrDefault(request.request.ReferenceId, token);
                if (queueItem == null)
                    throw new AppException(ExceptionEnum.RecordNotExist);


                if (assignedrequest.Exists(item => item.ApprovementQueueId == request.request.Id))
                {
                    var selectedRequest = assignedrequest.Where(item => item.ApprovementQueueId == request.request.Id).FirstOrDefault();
                    selectedRequest.UserId = request.request.UserID;
                    selectedUser.UpdateDate = DateTime.Now;
                   
                }
                else
                {
                    var newAssignmentRequest = new ApprovementRequestUser();
                    newAssignmentRequest.ApprovementQueueId = queueItem.Id;
                    newAssignmentRequest.UserId = request.request.UserID;
                    newAssignmentRequest.CreateDate = DateTime.Now;
                    newAssignmentRequest.CreateUser = _globalInfo.UserId;
                    newAssignmentRequest.UserName = selectedUser.UserName;
                    newAssignmentRequest.ProviderId = loggedInUser.ProviderId.Value;
                    await _unitOfWork.ApprovementRequestUser.AddAsync(newAssignmentRequest, token);
                }

                MailMethodsEnum mailMessage = MailMethodsEnum.PendingRequestReminder;
                await SendEmail(queueItem, mailMessage, selectedUser.UserName, token);
                await _unitOfWork.CompleteAsync(token);
                return true;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                throw;
            }
        }
        private async Task SendEmail(ApprovementQueue queueItem, MailMethodsEnum message,string toEmailAddress, CancellationToken token)
        {

            var validationResult = await _approvementQueueValidator.ValidateAsync(queueItem, token);
            if (!validationResult.IsValid)
            {
                throw new AppException("Validation to send email failed: " + string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
            }

            SendEmailInput model = SendEmailInput.Create(DateTime.Now.ToString(), message, queueItem.ProviderName,
                                queueItem.QuotationNo, toEmailAddress, message.ToString(),
                                queueItem.UserId, " ", queueItem.ProductTypeId);
            model.ReasonOfDecision = queueItem.ReasonOfDecision;
            model.UserName = queueItem.UserName;
            var emailRes = await _emailSender.SendMailAsync(model, token);

            if (!emailRes.IsSuccessStatusCode)
            {
                queueItem.SetError("Failed to send email");
                throw new AppException(ExceptionEnum.SendMailFailed);
            }
            else if (emailRes.IsSuccessStatusCode)
            {
                queueItem.SetError("Email sent");
               
            }
        }
    }
}
