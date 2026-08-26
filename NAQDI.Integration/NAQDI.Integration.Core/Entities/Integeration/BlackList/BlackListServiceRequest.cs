using CREDIT.Integration.Core.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Entities.Integeration.BlackList
{

    [Table(nameof(BlackListServiceRequest), Schema = "Intg")]
    public class BlackListServiceRequest : FullAuditEntity
    {
        public string ReferenceID { get; set; }
        public int ClientIDTypeCode { get; set; }
        public string ClientID { get; set; }
        public string ClientFullNameEn { get; set; }
        public string ClientFullNameAr { get; set; }
        public bool IsTheUserOnBlacklist { get; set; }
    }
}
