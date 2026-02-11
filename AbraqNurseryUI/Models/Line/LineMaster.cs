using System.Text.Json.Serialization;

namespace AbraqNurseryUI.Models.Line
{
    public class LineMaster
    {
        [JsonPropertyName("lineId")]
        public int LineId { get; set; }

        [JsonPropertyName("patchIdFK")]
        public int PatchIdFK { get; set; }

        [JsonPropertyName("lineCode")]
        public string? LineCode { get; set; }

        [JsonPropertyName("isActive")]
        public int IsActive { get; set; }

        [JsonPropertyName("remaks")]
        public string? Remaks { get; set; }

        // Additional properties if returned or mapped
        [JsonPropertyName("patchCode")]
        public string? PatchCode { get; set; }

        [JsonPropertyName("siteName")]
        public string? SiteName { get; set; }
    }
}
