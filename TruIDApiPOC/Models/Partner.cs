namespace TruIDApiPOC.Models
{
    /// <summary>
    /// Model representing a partner with API credentials.
    /// </summary>
    public class Partner
    {
        public string ? ApiKey { get; set; }      // Public key
        public string ? ApiSecret { get; set; }   // Private secret
    }
}
