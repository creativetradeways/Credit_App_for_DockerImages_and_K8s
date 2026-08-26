using System;
using System.ComponentModel.DataAnnotations;


namespace CREDIT.Core.Entities.MainDB.Version
{
    public class VersionTable
    {
        [Key]
       
        public int Id { get; set; }
        public string Platform { get; set; }
        public string VersionNumber { get; set; }
        public string CreateUserName { get; set; }
        public string UpdateUsername { get; set; }
        public string AppUrl { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
