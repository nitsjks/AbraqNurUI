using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AbraqNurseryUI.Models.Site
{
    public class SiteRequest
    {
        [Required]
        [Display(Name = "Site Name")]
        [JsonPropertyName("siteName")]
        public string SiteName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Location")]
        [JsonPropertyName("sLocation")]
        public string SLocation { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Total Land Area")]
        [JsonPropertyName("totalLandArea")]
        public decimal TotalLandArea { get; set; }

        [Required]
        [Display(Name = "Site In-Charge")]
        [JsonPropertyName("siteInCharge")]
        public string SiteInCharge { get; set; } = string.Empty;

        [JsonPropertyName("isActive")]
        public int IsActive { get; set; } = 1;

        [Display(Name = "Remarks")]
        [JsonPropertyName("remaks")]
        public string? Remaks { get; set; }
    }
}
