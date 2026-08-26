using MediatR;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Profile.Output;

namespace CREDIT.PersonalLoan.Application.Services.Profile.Queries.GetUserStatistics
{ 
    public record GetUserStatisticsQuery(int productId) : IRequest<GetUserStatisticsOutputDto>
    {
    }
}
