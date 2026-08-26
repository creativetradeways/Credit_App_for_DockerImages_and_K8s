using NAQDI.Core.Dto.Integraion.Funding;
using System.Collections.Generic;

namespace NAQDI.Core.Dto.Notification.Output
{
    public class NotificationOutput
    {
        public string ReferenceId { set; get; }
        public int StatusCode { set; get; }
        public List<ErrorDto> Errors { set; get; }

    }
}
