using MediatR;
using CREDIT.Auth.Application.Services;
using CREDIT.AutoLeasing.Application.Services.UseCases;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Repositories.Base;
using CREDIT.Core.UnitOfWork;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
using CREDIT.Application.DTO.Dto.Notification.Output;

namespace CREDIT.AutoLeasing.Application.Services.Funding.Commands
{
    public class CarDeliverdNotificationCommandHandler
        : IRequestHandler<CarDeliverdNotificationCommand, NotificationOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;     
        private readonly IMediator _mediator; 
        private readonly IAuthOtpService _oTpService; 
        private readonly GlobalInfo _globalInfo;

        public CarDeliverdNotificationCommandHandler(IUnitOfWork unitOfWork, 
            GlobalInfo globalInfo,     
            IAuthOtpService otpService,
            IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;     
            this._oTpService = otpService; 
            _mediator = mediator;   
        }
        public async Task<NotificationOutputDto> Handle(CarDeliverdNotificationCommand request, CancellationToken token)
        {
            NotificationOutputDto output = new NotificationOutputDto { ReferenceId = request. input.ReferenceId };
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

            if (request.input.StatusCode == 1 && request.input.DeliveredDate == null)
            {
                output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
                output.Errors = new List<ErrorDto> {
                            new ErrorDto {
                                Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
                                Field="Date" ,
                                Message="Date is null" } };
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


            string msg_en = "Dear, Your Vehicle has been delivered at " + request.input.DeliveredDate;
            string msg_ar = "عزيزى العميل لقد تم استلام سيارتك فى تاريخ " + request.input.DeliveredDate;

            await _mediator.Send(new SentToUserQuery(msg_ar, msg_en, product.CreateUser, Notification_Type.ProductDelivered.GetHashCode()), token);

            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Success;
            return output;
        }
    }
}
