namespace NQDI.Admin.Application.Dto
{
	public class ExportedFileDto
	{
		public byte[] FileContents { get; set; }
		public string ContentType { get; set; }
		public string FileName { get; set; }
	}
}
