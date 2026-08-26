using CREDIT.Core.Dto.NQDI;
using NQDI.Admin.Application.Dto;
using System;

namespace Credit.Admin.Application.Dto.ComplaintsDto
{
    public class ComplaintsDto : EntityDto
    {
        public string Name { set; get; }
        public string Id { set; get; }
        public string Email { set; get; }
        public string Phone { set; get; }
        public int ProductType { set; get; }
        public string Text { set; get; }
        public string CreateDate { set; get; }
    }


}
