using System.ComponentModel.DataAnnotations;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Funding.Input
{
    public class DownloadFundingDocumentInput
    {
        [Required(ErrorMessage = "ReferenceId Is Required")]
        public string ReferenceId { get; set; }

        [Required(ErrorMessage = "AttachmentCode Is Required")]
        public long AttachmentCode { set; get; }
    }

}
