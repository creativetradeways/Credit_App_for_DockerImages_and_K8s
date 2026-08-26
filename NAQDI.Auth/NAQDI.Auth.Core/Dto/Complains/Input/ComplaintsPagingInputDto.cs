
using CREDIT.Auth.Core.Dto.IDto;
using System;

namespace CREDIT.Auth.Core.Dto.Complains.Input
{

    public class ComplaintsPagingInputDto : PagingInputDto
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Name { set; get; }
        public string Email { set; get; }
        public string Phone { set; get; }
        public int ProductType { set; get; }
        public string Text { set; get; }
    }
}
