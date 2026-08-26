using System;
using System.ComponentModel.DataAnnotations;

namespace NQDI.Admin.Application.Dto.UserDto
{
	public class UserAllDto
	{
        [MaxLength(256)]
        public string UserName { get; set; }

        [MaxLength(50)]
        public string ClientId { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }

        [MaxLength(50)]
        public string ClientDateOfBirth { get; set; }

        public DateTime? LastSuccessLogin { set; get; }

        public DateTime? PartialyDeleteDate { set; get; }
        public bool PartialyDeleted { get; set; }
        public DateTime? DeleteDate { set; get; }
        public bool IsDeleted { set; get; }
        public string LastLoggedInCountry { get; set; }
        public bool IsBlocked { set; get; }
        public DateTime BlockDate { get; set; }

        public int UserTypeId { get; set; }

        //public string Id { get; set; }
        //[Filter]
        //public string UserName { get; set; }
        //public string FullName { get; set; }
        //[Filter]
        //public string PhoneNumber { get; set; }
        //[Filter]
        //public string Email { get; set; }
        //public string ManagerId { get; set; }
        //public string ManagerName { get; set; }
        //public long? DepartmentId { get; set; }
        //public string DepartmentName { get; set; }
        //public string BranchName { get; set; }
        //public bool IsSalesman { get; set; }
        //public string Status { get; set; }
        //public bool IsAdmin { get; set; }
    }
}
