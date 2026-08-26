using CREDIT.Core.Entities.Lookups;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CREDIT.Core.Entities. Providers
{
    [Table(nameof(ProviderForbiddenCountry), Schema = "Prv")]
    public class ProviderForbiddenCountry
    {
        [ForeignKey(nameof(Provider))]
        public long ProviderId { get; set; }
        public virtual Provider Provider { get; set; }

        
        [ForeignKey(nameof(Country))]
        public int CountryId { get; set; }
		public virtual Country Country { get; set; }
	}
}
