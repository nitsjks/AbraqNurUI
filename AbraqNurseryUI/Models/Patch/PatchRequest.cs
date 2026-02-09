using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AbraqNurseryUI.Models.Patch
{
    public class PatchRequest
    {
        [JsonPropertyName("patchID")]
        public int PatchID { get; set; }

        [Required]
        [Display(Name = "Site")]
        [JsonPropertyName("siteIDFK")]
        public int SiteIDFK { get; set; }

        [Required]
        [Display(Name = "Patch Code")]
        [JsonPropertyName("patchCode")]
        public string PatchCode { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Area (Marlas)")]
        [JsonPropertyName("area")]
        public decimal Area { get; set; }

        [JsonPropertyName("isActive")]
        public int IsActive { get; set; } = 1;

        [Display(Name = "Remarks")]
        [JsonPropertyName("remaks")]
        public string? Remaks { get; set; }
    }
}
