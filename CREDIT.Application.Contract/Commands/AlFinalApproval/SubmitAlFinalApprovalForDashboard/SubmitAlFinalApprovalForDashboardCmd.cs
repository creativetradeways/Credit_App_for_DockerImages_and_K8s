using MediatR;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Application.DTO.Dto.Notification.Input;
using CREDIT.Application.DTO.Dto.Notification.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.Contract.Commands.AlFinalApproval.SubmitAlFinalApprovalForDashboard
{
    public record SubmitAlFinalApprovalForDashboardCmd(long ApprovementQueueId) : IRequest
    {
    }
}
