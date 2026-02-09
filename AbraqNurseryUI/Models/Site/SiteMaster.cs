using System.Text.Json.Serialization;

namespace AbraqNurseryUI.Models.Site
{
    public class SiteMaster
    {
        [JsonPropertyName("siteID")]
        public int SiteId { get; set; }

        [JsonPropertyName("siteName")]
        public string? SiteName { get; set; }

        [JsonPropertyName("sLocation")]
        public string? SLocation { get; set; }

        [JsonPropertyName("totalLandArea")]
        public decimal TotalLandArea { get; set; }

        [JsonPropertyName("siteInCharge")]
        public string? SiteInCharge { get; set; }

        [JsonPropertyName("isActive")]
        public int IsActive { get; set; }

        [JsonPropertyName("remaks")]
        public string? Remaks { get; set; }
    }
}
