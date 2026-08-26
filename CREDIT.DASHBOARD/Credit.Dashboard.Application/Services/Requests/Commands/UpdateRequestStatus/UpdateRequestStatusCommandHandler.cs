using MediatR;
using System.Threading.Tasks;
using System.Threading;
using CREDIT.Core.UnitOfWork;
using CREDIT.Core.Enum;
using System;
using CREDIT.Core.Global;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Notifications;
using CREDIT.Core.Dto.Integraion.Email;
using Credit.Dashboard.Application.Validators;
using System.Linq;
using CREDIT.Application.Contract.Commands.AddPersonLContract;
using CREDIT.Application.DTO.Dto.Notification.Input;
using CREDIT.AutoLeasing.Application.Services.FinalApprovalRequests.Commands.AddALContract;
using CREDIT.CreditCard.Application.Services.FinalApprovalRequests.Commands.AddCcContract;
using CREDIT.PropertyLoan.Application.Services.FinalApprovalRequests.Commands.AddPLContract;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Application.Contract.Commands.AlFinalApproval.SubmitAlFinalApprovalForDashboard;
using CREDIT.Application.Contract.Commands.PlFinalApproval.SubmitPlFinalApprovalForDashboard;
using CREDIT.Application.Contract.Commands.PrpFinalApproval.SubmitPrpFinalApprovalForDashboard;
using CREDIT.Application.Contract.Commands.CrdFinalApproval.SubmitCrdFinalApprovalForDashboard;
using CREDIT.Application.DTO.Dto.Notification.Output;

namespace Credit.Dashboard.Application.Services.Requests.Commands
{
	public class UpdateRequestStatusCommandHandler : IRequestHandler<UpdateRequestStatusCommand, bool> 
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly GlobalInfo _globalInfo;
		private readonly IEmailNotification _emailSender;
		private readonly ApprovementQueueValidator _approvementQueueValidator;
		private readonly IMediator _mediator;
		private readonly IProviderUserManager _userManager;

		public UpdateRequestStatusCommandHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo, IEmailNotification emailSender, ApprovementQueueValidator approvementQueueValidator, IMediator mediator, IProviderUserManager userManager)
		{
			_unitOfWork = unitOfWork;
			_globalInfo = globalInfo;
			_emailSender = emailSender;
			_approvementQueueValidator = approvementQueueValidator;
			_mediator = mediator;
			_userManager = userManager;
		}

		public async Task<bool> Handle(UpdateRequestStatusCommand request, CancellationToken token)
		{
			var loggedInUser = await _userManager.GetProviderUserByUserId(_globalInfo.UserId) ?? throw new AppException(ExceptionEnum.UserNotLoggedIn);

			if (request.request.ReferenceId == null)
				throw new AppException(ExceptionEnum.ReferenceIdNotValid);

			var queueItem = await _unitOfWork.ApprovementQueue.GetFirstOrDefault(request.request.ReferenceId, token);
			if (queueItem == null)
				throw new AppException(ExceptionEnum.RecordNotExist);

			MailMethodsEnum mailMessage = MailMethodsEnum.AcceptLoanRequest;

			if (queueItem.RequestStatus == RequestStatusEnum.Approved.ToString() ||
				  queueItem.RequestStatus == RequestStatusEnum.Rejected.ToString() ||
				  queueItem.RequestStatus == RequestStatusEnum.ModificationRequested.ToString())
			{
				throw new AppException(ExceptionEnum.RecordUpdateFailed);
			}


			try
			{


				switch (request.request.Status)
				{
					case RequestStatusEnum.Approved:
						//	queueItem.RequestStatus = RequestStatusEnum.Approved.ToString();
						queueItem.ReasonOfDecision = request.request.ReasonOfDecision ?? " ";
						mailMessage = MailMethodsEnum.AcceptLoanRequest;
						//await AddContract(queueItem, token);
						if (queueItem.ProductTypeId == (int)ProductTypeEnum.PersonalLoan)
							await _mediator.Send(new SubmitPlFinalApprovalForDashboardCmd(queueItem.Id));
						else if (queueItem.ProductTypeId == (int)ProductTypeEnum.AutoLeasing)
							await _mediator.Send(new SubmitAlFinalApprovalForDashboardCmd(queueItem.Id));
						else if (queueItem.ProductTypeId == (int)ProductTypeEnum.PropertyLoan)
							await _mediator.Send(new SubmitPrpFinalApprovalForDashboardCmd(queueItem.Id));
						else if (queueItem.ProductTypeId == (int)ProductTypeEnum.CreditCard)
							await _mediator.Send(new SubmitCrdFinalApprovalForDashboardCmd(queueItem.Id));
						queueItem.RequestStatus = RequestStatusEnum.Approved.ToString();
						break;

					case RequestStatusEnum.Rejected:
						if (request.request.ReasonOfDecision == null)
							throw new AppException(ExceptionEnum.FieldIsRequired);

						queueItem.ErrorCode = (int)StatusCodeEnum.Failure;
						queueItem.RequestStatus = RequestStatusEnum.Rejected.ToString();
						queueItem.ReasonOfDecision = request.request.ReasonOfDecision;
						mailMessage = MailMethodsEnum.RejectLoanRequest;
						break;

					case RequestStatusEnum.ModificationRequested:
						if (request.request.ReasonOfDecision == null)
							throw new AppException(ExceptionEnum.FieldIsRequired);

						queueItem.ErrorCode = (int)StatusCodeEnum.ModifyRequest;
						queueItem.RequestStatus = RequestStatusEnum.ModificationRequested.ToString();
						queueItem.ReasonOfDecision = request.request.ReasonOfDecision;
						mailMessage = MailMethodsEnum.ModifyLoanRequest;
						break;

					default:
						throw new AppException(ExceptionEnum.ModelNotValid);
				}
			}

            catch (Exception ex)
            {
                // log error if needed
                // _logger.LogError(ex, "Approval dashboard update failed");

                throw new AppException(ExceptionEnum.RecordUpdateFailed, ex);
            }


            queueItem.SetProcessedOn(DateTime.Now);
			queueItem.DecisionMadeByUserId = _globalInfo.UserId;

			await SendEmail(queueItem, mailMessage, token);

			await _unitOfWork.CompleteAsync(token);


			return true;
		}

		private async Task<NotificationOutputDto> AddContract(ApprovementQueue queue, CancellationToken token)
		{
			try
			{
                var input = new SignNafithContractNotificationInPutDto
				{
					ReferenceId = queue.ReferenceId,
					StatusCode = 1
				};
				NotificationOutputDto output;
				switch (queue.ProductTypeId)
				{
					case 1:
						output = await _mediator.Send(new AddPersonLContractCommand(input, queue.ProductTypeId), token);
						break;
					case 2:
						output = await _mediator.Send(new AddPLContractCommand(input, queue.ProductTypeId), token);
						break;
					case 3:
						output = await _mediator.Send(new AddALContractCommand(input, queue.ProductTypeId), token);
						break;
					case 4:
						output = await _mediator.Send(new AddCcContractCommand(input, queue.ProductTypeId), token);
						break;
					default:
						throw new AppException("Invalid ProductTypeId");
				}

				if(output == null || output.StatusCode != 1)
					throw new AppException("An error occurred while adding contract");

				return output;
			}
			catch (Exception ex)
			{
				throw new AppException($"Error while adding contract: {ex.Message}");
			}
		}

		private async Task SendEmail(ApprovementQueue queueItem, MailMethodsEnum message, CancellationToken token)
		{

			var validationResult = await _approvementQueueValidator.ValidateAsync(queueItem, token);
			if (!validationResult.IsValid)
			{
				throw new AppException("Validation to send email failed: " + string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
			}

			SendEmailInput model = SendEmailInput.Create(DateTime.Now.ToString(), message, queueItem.ProviderName,
								queueItem.QuotationNo, queueItem.CreateUserName, message.ToString(),
								queueItem.UserId, " ", queueItem.ProductTypeId);
			model.ReasonOfDecision = queueItem.ReasonOfDecision;
			model.UserName = queueItem.UserName;
			var emailRes = await _emailSender.SendMailAsync(model, token);

			if (!emailRes.IsSuccessStatusCode)
			{
				queueItem.SetError("Failed to send email");
				//await _unitOfWork.CompleteAsync(token);
				throw new AppException(ExceptionEnum.SendMailFailed);
			}
			else if (emailRes.IsSuccessStatusCode)
			{
				queueItem.SetError("Email sent");
				//await _unitOfWork.CompleteAsync(token);
			}
		}
	}
}
