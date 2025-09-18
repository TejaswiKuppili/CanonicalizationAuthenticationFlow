using TruIDApiPOC.Models;

namespace TruIDApiPOC.Services
{
    /// <summary>
    /// Manages and retrieves partner information.
    /// </summary>
    public class PartnerRepository
    {
        private readonly Dictionary<string, Partner> _partners = new();

        public PartnerRepository()
        {
            // Provision a sample partner
            _partners.Add("partner-public-key", new Partner
            {
                ApiKey = "partner-public-key",
                ApiSecret = "partner-private-secret"
            });
        }

        public Partner? GetPartnerByApiKey(string apiKey)
        {
            _partners.TryGetValue(apiKey, out var partner);
            return partner;
        }
    }
}
