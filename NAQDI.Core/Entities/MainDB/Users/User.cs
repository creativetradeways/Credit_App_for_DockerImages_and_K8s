using CREDIT.Core.Entities.Base;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities. Users
{
    /// <summary>
    /// user table mapped from identity db , will be inserted in personal db 
    /// if not exist in init inquiry stage
    /// </summary>
    [Table(nameof(User))]
    public class User : FullAuditEntity
    {
        public static User CreateTheUser(string Id, string UserName, string Email, string PhoneNumber, 
            string ClientId, string dateOfBirth, int clientTypeId) {

            return new User
            {
                Id = Id,
                UserName = UserName,
                Email = Email,
                PhoneNumber = PhoneNumber,
                ClientId = ClientId,
                DateOfBirth = dateOfBirth,
                CreateDate = DateTime.Now,
                ClientTypeId = clientTypeId
            };
                                  
        }                        
        
        public void UpdatePhoneAndEmail(string phone, string email)
        {
            if(!string.IsNullOrEmpty(phone))
                this.PhoneNumber = phone;

            if (!string.IsNullOrEmpty(email))
                this.Email = email;
        }

        public int ClientTypeId { get; private set; }

        [StringLength(10)]       
        public string ClientId { get; private set; }
        
        [Key]                    
        [StringLength(128)]
        public string Id { get; private set; }
        
        [StringLength(256)]
        public string UserName { get; set;}
        
        [StringLength(256)]
        public string Email { get; private set; }
        
        [StringLength(50)]
        public string PhoneNumber { get; set; }
        
        public int? YakeenClientId { set; get; }
        public int? SimahReportId { set; get; }
        public long? DakhleeClientId { set; get; }
        public int? YakeenAddressId { set; get; }
        public bool IsActive { get; set; }

        public string DateOfBirth { get; set; }
    }
}
