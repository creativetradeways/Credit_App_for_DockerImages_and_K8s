using System.ComponentModel.DataAnnotations;

namespace CREDIT.Application.DTO.Dto.Funding.Input
{
    public class DownloadFundingDocumentInputDto
    {
        [Required(ErrorMessage = "ReferenceId Is Required")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Invalid characters in reference id.")]
        public string ReferenceId { get; set; }


        [Required(ErrorMessage = "AttachmentCode Is Required")]
        public long AttachmentCode { set; get; }
    }

}
