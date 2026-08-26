using Credit.Admin.Application.Dto.ComplaintsDto;
using Credit.Admin.Application.Dto.Provider;
using Credit.Admin.Application.Services.Interfaces;
using CREDIT.Auth.Core.Dto.Complains.Input;
using CREDIT.Auth.Core.Entities.Complains;
using CREDIT.Auth.Core.Entities.Tickets;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Core;
using CREDIT.Core.Global;
using NQDI.Admin.Application.Dto;
using NQDI.Admin.Core.IDto.Notification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
namespace NQDI.Admin.Application.Services
{
    public class ComplaintsService : IComplaintsService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly GlobalInfo globalInfo;
        private readonly AppSettingsConfiguration appSettings;
        public ComplaintsService(IUnitOfWork unitOfWork, GlobalInfo globalInfo, AppSettingsConfiguration appSettings)
        {
            this.unitOfWork = unitOfWork;
            this.globalInfo = globalInfo;
            this.appSettings = appSettings;
        }
        public async Task<PagingResultDto<ComplaintsDto>> GetAll(ComplaintsPagingInputDto pagingInputDto, CancellationToken token)
        {
            var result = new PagingResultDto<ComplaintsDto>();
            List<ComplaintsDto> ProviderDto = await GetAllData(pagingInputDto, token);
            result.Total = ProviderDto.Count;
            if (ProviderDto != null && ProviderDto.Count > 0)
                result.Result = ProviderDto.Skip(pagingInputDto.PageNumber * pagingInputDto.PageSize - pagingInputDto.PageSize).Take(pagingInputDto.PageSize).ToList();
            return result;
        }


        private async Task<List<ComplaintsDto>> GetAllData(ComplaintsPagingInputDto pagingInputDto, CancellationToken token)
        {
            List<ComplaintsDto> CompalintsDto = new List<ComplaintsDto>();
            var Complaints = await this.unitOfWork.Complain.GetAllAsync(pagingInputDto, token);
            CompalintsDto = Mapper.MapperObject.Mapper.Map<List<ComplaintsDto>>(Complaints.Item1);
            return CompalintsDto;
        }



        public async Task<bool> AddComplainComment(string commentInput, int compalintID, CancellationToken token)
        {
            var complaintComment = new ComplainComment
            {
                CreateDate = DateTime.Now,
                Comment = commentInput,
                ComplainId = compalintID,
                CreateUserName = this.globalInfo.UserName,
                CreateUser = this.globalInfo.UserId
            };
           
            await unitOfWork.ComplainComment.AddAsync(complaintComment, token);
            await unitOfWork.CompleteAsync(token);
            return true;

        }


        public async Task<List<ComplainCommentDto>> GetComplainComment(int complainId, CancellationToken token)
        {
            List<ComplainCommentDto> complainCommentDto = new List<ComplainCommentDto>();
            var complainComment = await unitOfWork.ComplainComment.GetAllComplainComment(complainId, token);
            complainCommentDto = Mapper.MapperObject.Mapper.Map<List<ComplainCommentDto>>(complainComment);
            return complainCommentDto;
        }

    }
}