using System;
using CREDIT.Auth.Core.Dto.IDto;

namespace Credit.Admin.Application.IDto.UserTicket
{
    public class ExportUserTicketsInputDto : PagingInputDto
    {
        public DateTime? StartDate { get; set; }
       
        public DateTime? EndDate { get; set; }
      
        public string Format { get; set; }
    }
}
