using NAQDI.AutoLeasing.Core.Dto.Integraion.Funding;
using NAQDI.AutoLeasing.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Dto.Integraion.Sayarah
{
    public class AmountTransferResponseDto
    {
        public string ReferenceId { set; get; }
        public StatusCodeEnum StatusCode { get; set; }
        public List<ErrorDto> Errors { get; set; }
    }
}
