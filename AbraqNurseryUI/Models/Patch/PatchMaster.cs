using System.Text.Json.Serialization;

namespace AbraqNurseryUI.Models.Patch
{
    public class PatchMaster
    {
        [JsonPropertyName("patchID")]
        public int PatchID { get; set; }

        [JsonPropertyName("siteIDFK")]
        public int SiteIDFK { get; set; }

        [JsonPropertyName("patchCode")]
        public string? PatchCode { get; set; }

        [JsonPropertyName("area")]
        public decimal? Area { get; set; }

        [JsonPropertyName("isActive")]
        public int? IsActive { get; set; }

        [JsonPropertyName("remaks")]
        public string? Remaks { get; set; }

        // Additional properties if returned by API
        [JsonPropertyName("siteName")]
        public string? SiteName { get; set; }
    }
}
