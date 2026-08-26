using MediatR;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.UnitOfWork;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.Notification.Output;

namespace CREDIT.PropertyLoan.Application.Services.Funding.Commands
{
    public class ProductDeliverNotificationCommandHandler : IRequestHandler<ProductDeliverNotificationCommand, NotificationOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IYakeenService _yakeenService;
        private readonly GlobalInfo _globalInfo;
        private readonly IUtilities _utilities;
        private readonly IMediator _mediator;
        public ProductDeliverNotificationCommandHandler(
            IUnitOfWork unitOfWork,
            IYakeenService yakeenService,
            GlobalInfo globalInfo,
            IUtilities utilities,
            IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _yakeenService = yakeenService;
            _globalInfo = globalInfo;
            _utilities = utilities;
            _mediator = mediator;
        }
        public async Task<NotificationOutputDto> Handle(ProductDeliverNotificationCommand request, CancellationToken token)
        {
            NotificationOutputDto output = new NotificationOutputDto { ReferenceId = request.input.ReferenceId };
            if (request.input == null)
            {
                output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
                output.Errors = new List<ErrorDto> {
                    new ErrorDto {
                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
                        Field="Request" ,
                        Message="Request message is null" } };
                return output;
            }

            if (string.IsNullOrEmpty(request.input.ReferenceId))
            {
                output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
                output.Errors = new List<ErrorDto> {
                    new ErrorDto {
                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
                        Field="ReferenceId" ,
                        Message="ReferenceId is null" } };
                return output;
            }

            if (request.input.StatusCode == null || request.input.StatusCode < 1)
            {
                output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
                output.Errors = new List<ErrorDto> {
                    new ErrorDto {
                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
                        Field="StatusCode" ,
                        Message="StatusCode is null" } };
                return output;
            }

            if (request.input.StatusCode == 1 && request.input.DeliverDate == null)
            {
                output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
                output.Errors = new List<ErrorDto> {
                    new ErrorDto {
                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
                        Field="DeliverDate" ,
                        Message="DeliverDate is null" } };
                return output;
            }

            var loanRequest = await _unitOfWork.UserLoan.GetLoanByReferenceId(request.input.ReferenceId, token);
            if (loanRequest == null)
            {
                output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
                output.Errors = new List<ErrorDto> {
                    new ErrorDto {
                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
                        Field="ReferenceId" ,
                        Message="ReferenceId not valid" } };
                return output;
            }

            loanRequest = CREDIT.PropertyLoan.Application.Mapper.MapperObject.Mapper.Map<UserLoan>(request.input);
            loanRequest.IsAmountTransfered = true;

            await _unitOfWork.CompleteAsync(token);

            string message_ar = $"عزيزي، لقدتمت الموافقة  على طلبك للحصول على طلبك التمويل الشخصى من {loanRequest.ProviderName}. ";
            string message_en = $"Dear, Your finance request Personal Loan has been Accepted by {loanRequest.ProviderName}. ";


            await _mediator.Send(new SentToUserQuery(message_ar, message_en, loanRequest.CreateUser, Notification_Type.ProductDelivered.GetHashCode()), token);

            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Success;
            return output;
        } 
    }
}
