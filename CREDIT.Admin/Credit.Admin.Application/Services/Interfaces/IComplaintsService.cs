using Credit.Admin.Application.Dto.ComplaintsDto;
using CREDIT.Auth.Core.Dto.Complains.Input;
using NQDI.Admin.Application.Dto;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Credit.Admin.Application.Services.Interfaces
{
    public interface IComplaintsService
    {
        Task<PagingResultDto<ComplaintsDto>> GetAll(ComplaintsPagingInputDto pagingInputDto, CancellationToken token);
        Task<bool> AddComplainComment(string commentInput, int compalintID, CancellationToken token);
        Task<List<ComplainCommentDto>> GetComplainComment(int complainId, CancellationToken token);

    }
}
