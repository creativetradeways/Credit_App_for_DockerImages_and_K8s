using System;


namespace Credit.Admin.Application.Dto.ComplaintsDto
{
     public class ComplainCommentDto
    {
        public string CreateUser { get; set; }
        public string CreateUserName { get; set; }
        public string UpdateUser { get; set; }
        public string UpdateUserName { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public long Id { get; set; }
        public int ComplainId { get; set; }
        public string Comment { get; set; }
    }
}
