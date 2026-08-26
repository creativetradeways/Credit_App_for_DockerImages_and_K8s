using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Dto.Integraion.Attachment
{
    public class SubmitAttachmentsResponseDto
    {
        public string ReferenceId { set; get; }
        public StatusCodeEnum StatusCode { set; get; }
        public List<ErrorDto> Errors { get; set; }
    }
}
