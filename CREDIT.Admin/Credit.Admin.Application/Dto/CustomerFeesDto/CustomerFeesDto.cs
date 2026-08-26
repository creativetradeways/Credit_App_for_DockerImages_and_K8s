using CREDIT.Core.Enum;
using System;

namespace Credit.Admin.Application.Dto.CustomerFeesDto
{
    public class CustomerFeesDto
    {
        public long Id { get; set; }
        public decimal Amount { get; set; }
        public ProductTypeEnum ProductType { set; get; }
        public string CreateUser { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime UpdateDate { get; set; }
        public string UpdateUser { get; set; }

    }
}
