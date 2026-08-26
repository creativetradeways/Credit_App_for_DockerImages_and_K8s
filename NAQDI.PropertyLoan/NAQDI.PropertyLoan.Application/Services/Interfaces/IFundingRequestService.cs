using Microsoft.AspNetCore.Http;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Dto.Funding.Output;
using CREDIT.Core.Dto.Notification.Output;
using CREDIT.Core.Entities.Funding;
using System.Collections.Generic;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Attachment.Input;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Application.DTO.Dto.Notification.Output;
using CREDIT.Application.DTO.Dto.Notification.Input;
using CREDIT.Application.DTO.Dto.Profile.Output;
using System.Threading;

namespace CREDIT.PropertyLoan.Application.Services.UseCases
{
    //public interface IFundingRequestService
    //{
    //    Task<List<GetActiveFundingRequestsOutputDto>> GetActiveFundingRequests(int ProductTypeId, CancellationToken token);
    //    Task<SendOTPOutputDto> SendOtp(SendOtpInputDto input, int productTypeId, CancellationToken token);
    //    Task<NotificationOutputDto> GetFundingByNotification(FundingResponseDto input, int productTypeId, CancellationToken token);
    //    Task<UpdateInitialFundingOutputDto> UpdateInitialFundingRequest(UpdateInitialFundingInputDto input, int productTypeId, CancellationToken token);
    //    Task<VerifyOTPOutputDto> VerifyOtp(VerifyOTPInputDto input, int productTypeId, CancellationToken token);
    //    UploadAccountStatementOutputDto UploadAccountStatement(IFormFile file, string referenceId, CancellationToken token);
    //    Task<NotificationOutputDto> ProductDeliverNotification(ProductDeliverNotificationInputDto input, CancellationToken token);
    //    Task<NotificationOutputDto> CommissionTransferNotification(CommissionTransferNotificationInputDto input, CancellationToken token);
    //    Task<CanGetFundingOutputDto> CanGetFunding(CanGetFundingInputDto input, CancellationToken token);
    //    Task<UploadAttachmentOutputDto> UploadFundingFiles(List<UploadFundingAttachmentInputDto> input, int productTypeId, CancellationToken token);
    //}
}
