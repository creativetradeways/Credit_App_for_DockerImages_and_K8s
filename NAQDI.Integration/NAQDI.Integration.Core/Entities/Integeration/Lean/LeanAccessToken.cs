using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Integration.Core.Entities.Integeration.Lean
{
	[Table(nameof(LeanAccessToken), Schema = "Intg")]
	public class LeanAccessToken
	{
		[Key]
		public int Id { get; set; }
		public string Token { get; set; } = string.Empty;
		public string TokenType { get; set; } = "Bearer";
		public string Scope { get; set; } = "api";
		public DateTime ExpiresAt { get; set; } 
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	}
}
