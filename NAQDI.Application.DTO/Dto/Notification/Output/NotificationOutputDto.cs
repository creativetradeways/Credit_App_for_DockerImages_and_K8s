using CREDIT.Core.Dto.Integraion.Funding;
using System.Collections.Generic;

namespace CREDIT.Application.DTO.Dto.Notification.Output
{
    public class NotificationOutputDto
    {
        public string ReferenceId { set; get; }
        public int StatusCode { set; get; }
        public List<ErrorDto> Errors { set; get; }

    }
}
