using MediatR;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services.Interfaces;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
using CREDIT.Application.DTO.Dto.Notification.Output;

namespace CREDIT.AutoLeasing.Application.Services.Funding.Commands
{
    public class ProductDeliverNotificationCommandHandler : IRequestHandler<ProductDeliverNotificationCommand, NotificationOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork; 
        private readonly IMediator _mediator;
        public ProductDeliverNotificationCommandHandler(
            IUnitOfWork unitOfWork,  
            IMediator mediator)
        {
            _unitOfWork = unitOfWork;   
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

            if (request.input.StatusCode == 1 && request.input.TransferDate == null)
            {
                output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
                output.Errors = new List<ErrorDto> {
                    new ErrorDto {
                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
                        Field="TransferDate" ,
                        Message="TransferDate is null" } };
                return output;
            }

            var product = await _unitOfWork.UserVehcile.GetUserVehcileByReferenceId(request.input.ReferenceId, token);
            if (product == null)
            {
                output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
                output.Errors = new List<ErrorDto> {
                    new ErrorDto {
                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
                        Field="ReferenceId" ,
                        Message="ReferenceId not valid" } };
                return output;
            }

            Mapper.MapperObject.Mapper.Map(request.input, product);

            await _unitOfWork.CompleteAsync(token);


            string msg_ar = $"عزيزي، لقدتمت الموافقة  على طلبك للحصول على طلبك تمويل سيارة من {product.ProviderName}. ";
            string msg_en = $"Dear, Your finance request Autoleasing Loan has been Accepted by {product.ProviderName}. ";

            await _mediator.Send(new SentToUserQuery(msg_ar, msg_en, product.CreateUser, Notification_Type.ProductDelivered.GetHashCode()), token);

            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Success;
            return output;
        } 
    }
}
