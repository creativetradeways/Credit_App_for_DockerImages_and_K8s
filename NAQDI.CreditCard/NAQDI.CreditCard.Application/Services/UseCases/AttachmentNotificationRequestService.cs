using CREDIT.Core;
using CREDIT.Core.Dto.Integraion.Attachment;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Attachment;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Inegration.Funding;
using CREDIT.CreditCard.Application.Services.UseCases;
using CREDIT.Core.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AttachmentToUploadByClient = CREDIT.Core.Dto.Integraion.Attachment.AttachmentToUploadByClient; 
using AppException = CREDIT.Core.Global.AppException;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
using CREDIT.Core.Notifications;
using AutoMapper;
using CREDIT.Core.Entities.Lookups;
using System.Threading;
using CREDIT.Application.DTO.Dto.Attachment.Input;
using CREDIT.Application.DTO.Dto.Profile.Output;
using CREDIT.Application.DTO.Dto.Profile.Input;
using CREDIT.Application.DTO.Dto.Notification.Output;
using CREDIT.Application.DTO.Dto.Notification.Input;
using CREDIT.Auth.Infrastructure.Notification;
using CREDIT.Integration.Application.Services.Interfaces;

using IEmailNotification = CREDIT.Core.Notifications.IEmailNotification;
using ISmsNotification = CREDIT.Core.Notifications.ISmsNotification;
using Notification_Type = CREDIT.Core.Enum.Notification_Type;
using MediatR;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;

namespace CREDIT.CreditCard.Application.Services.UseCases
{
    //public class AttachmentNotificationRequestService : IAttachmentNotificationRequestService
    //{
    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly Core.Global.GlobalInfo _globalInfo;
    //    private readonly AppSettingsConfiguration _settings;
    //    private readonly IEmailNotification _mailSender;
    //    private readonly IMailCreator _mailCreator;
    //    private readonly IMediator _mediator;
    //    private readonly IFundingProviderFactory _fundingProviderFactory;
    //    

    //    public AttachmentNotificationRequestService(IUnitOfWork unitOfWork, Core.Global.GlobalInfo globalInfo,
    //        AppSettingsConfiguration settings, IEmailNotification mailSender,
    //        IMailCreator mailCreator, IMediator mediator,
    //         IFundingProviderFactory fundingProviderFactory, IFileService fileService)
    //    {
    //        _unitOfWork = unitOfWork;
    //        _globalInfo = globalInfo;
    //        _settings = settings;
    //        _mailSender = mailSender;
    //        _mailCreator = mailCreator;
    //        _mediator = mediator;
    //        _fundingProviderFactory = fundingProviderFactory;
    //        
    //    }


    //    public async Task<NotificationOutputDto> RequestAttachmentsNotification(RequestAttachmentsInputDto input, int productId, CancellationToken token)
    //    {
    //        NotificationOutputDto output = new NotificationOutputDto { ReferenceId = input?.ReferenceId };
    //        if (input == null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="Request" ,
    //                    Message="Request message is null" } };
    //            return output;
    //        }
    //        if (string.IsNullOrEmpty(input.ReferenceId))
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="ReferenceId" ,
    //                    Message="ReferenceId is null" } };
    //            return output;
    //        }
    //        var funding = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, productId , token);
    //        if (funding == null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="ReferenceId" ,
    //                    Message="ReferenceId not valid" } };
    //            return output;
    //        }
    //        var attachmentRequest = Mapper.MapperObject.Mapper.Map<AttachmentNotificationRequest>(input);
    //        await _unitOfWork.AttachmentNotificationRequest.AddAsync(attachmentRequest, token);
    //        await _unitOfWork.CompleteAsync(token);

    //        string names_en = "";
    //        string names_ar = "";
    //        foreach (var item in input.AttachmentToUploadByClient)
    //        {
    //            names_en += " " + item.AttachmentNameEn;
    //            names_ar += " " + item.AttachmentNameEn;
    //        }
    //        string msg_ar = $"عزيزي، لإكمال طلبت للمنتج التمويلي {names_ar} نأمل إرفاق المستندات التالية ";
    //        string msg_en = $"Dear to complete your finance application, please attach the following files: {names_en} ";

    //        await _mediator.Send(new SentToUserQuery(msg_ar,msg_en, funding.CreateUser, Notification_Type.AttachmentNotification.GetHashCode(),
    //            attachmentRequest.Id.ToString(), "Upload Attachment"), token );

    //        output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Success;
    //        return output;
    //    }

    //    public async Task<List<GetAttachmentNotificationOutputDto>> GetAttachmentNotificationDetails(GetAttachmentNotificationInputDto input, CancellationToken token)
    //    {
    //        var output = new GetAttachmentNotificationOutputDto();
    //        var notification = await _unitOfWork.AttachmentNotificationRequest.GetByIdAsync(input.Id.Value, token);
    //        if (notification == null)
    //        {
    //            throw new AppException(ExceptionEnum.ItemNotFound);
    //        }
    //        var attachmnetToUpload = await _unitOfWork.AttachmentToUpload.GetAttachmentToUploadByNotificationId(notification.Id, token);
    //        if (attachmnetToUpload == null)
    //        {
    //            throw new AppException(ExceptionEnum.ItemNotFound);
    //        }
    //        return Mapper.MapperObject.Mapper.Map<List<GetAttachmentNotificationOutputDto>>(attachmnetToUpload);
    //    }

    //    public async Task<UploadAttachmentOutputDto> UploadAttachment(List<UploadAttachmentInputDto> input, int productId, CancellationToken token)
    //    {
    //        var output = new UploadAttachmentOutputDto();
    //        var notification = await _unitOfWork.AttachmentNotificationRequest.GetByIdAsync(input[0].AttachmentNotificationRequestId , token);
    //        if (notification == null)
    //        {
    //            throw new AppException(ExceptionEnum.ItemNotFound);
    //        }

    //        var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(notification.ReferenceId, productId , token);
    //        if (fundingResponse == null)
    //        {
    //            throw new AppException(ExceptionEnum.ItemNotFound);
    //        }

    //        var provider = await _unitOfWork.Provider.GetById(fundingResponse.ProviderId, token);
    //        if (provider == null)
    //        {
    //            throw new AppException(ExceptionEnum.ProviderNotFound);
    //        }
    //        var fundingProvider = _fundingProviderFactory.Create(provider);
    //        if (fundingProvider == null)
    //        {
    //            throw new AppException(ExceptionEnum.ProviderNotFound);
    //        }

    //        var requestModel = new SubmitAttachmentsRequestDto();
    //        requestModel.ReferenceId = fundingResponse.ReferenceId;
    //        requestModel.AttachmentToUploadByClient = new List<AttachmentToUploadByClient>();
    //        foreach (var item in input)
    //        {
    //            requestModel.AttachmentToUploadByClient.Add(new AttachmentToUploadByClient
    //            {
    //                AttachmentCode = item.AttachmentCode,
    //                AttachmentFormatCode = GetFormatCode(item.FileName),
    //                AttachmentFileUrl = _settings.SystemUrl.DownloadFile + item.FileName
    //            });
    //        }
    //        var result = fundingProvider.SubmitAttachments(requestModel, fundingResponse.CreateUser, Core.Global.GlobalInfo.Channel, fundingResponse.ExternalId, ProductTypeEnum.CreditCard, token);
    //        if (result == null || result.StatusCode != StatusCodeEnum.Success)
    //        {
    //            throw new AppException(ExceptionEnum.FailedToSubmitAttachmnet);
    //        }

    //        foreach (var item in input)
    //        {
    //            if (_mediator.CopyFileToActualFolder(item.FileName, _mediator.GetTempAttachmentPath(), _mediator.GetActualAttachmentPath()))
    //            {
    //                _mediator.DeleteFileFromTempFolder(item.FileName);
    //            }
    //            else
    //            {
    //                throw new AppException(ExceptionEnum.FailedToSubmitAttachmnet);
    //            }
    //        }
    //        var listOfUpload = Mapper.MapperObject.Mapper.Map<List<UserUploadedAttachment>>(input);
    //        listOfUpload = listOfUpload.Select(x =>
    //        {
    //            x.CreateDate = DateTime.Now;
    //            x.CreateUser = _globalInfo.UserId;
    //            x.ReferenceId = notification.ReferenceId;
    //            x.CreateUserName= _globalInfo.UserName;
    //            return x;
    //        }).ToList();

    //        _unitOfWork.UserUploadedAttachment.AddRangeAsync(listOfUpload, token);
    //        _unitOfWork.CompleteAsync(token);
    //        output.Submitted = true;
    //        return output;
    //    }

    
    //    private int GetFormatCode(string name )
    //    {
    //        var extention = name.Split(".")[1];
    //        switch (extention)
    //        {
    //            case "pdf":
    //                return (int)FormatType.PDF;
    //            case "jpg":case "jpeg":case "png":
    //                return (int)FormatType.Image;
    //            case "xlsx":
    //                return (int)FormatType.Excel;
    //            default: return 0;
    //        }
    //    }
    //}
}
