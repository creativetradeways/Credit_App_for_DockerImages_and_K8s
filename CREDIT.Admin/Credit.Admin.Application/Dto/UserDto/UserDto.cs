using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace NQDI.Admin.Application.Dto.UserDto
{
	public class UserDto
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
        //public string ManagerId { get; set; }
        //public long? DepartmentId { get; set; }
        //public long? BranchId { get; set; }
        //[Required(ErrorMessage = "User Name is required")]
        //public string UserName { get; set; }
        //public string FullName { get; set; }
        //[Required(ErrorMessage = "Email is required")]
        //[RegularExpression(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$", ErrorMessage = "Email not valid")]
        //public string Email { get; set; }
        //public bool IsStopped { get; set; }
        //public bool IsSalesman { get; set; }
        //[Required(ErrorMessage = "Password is required")]
        //public string Password { get; set; }
        //[Required(ErrorMessage = "Phone Number is required")]
        //[RegularExpression(@"^(9665)(5|0|3|6|4|9|1|8|7)([0-9]{7})$", ErrorMessage = "Not a valid phone number, Phone number must begin with 9665")]
        //public string PhoneNumber { get; set; }
        //public IList<UserRoleDto> UserRoles { get; set; }
    }
}
