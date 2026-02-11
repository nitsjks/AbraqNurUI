using System.Text.Json.Serialization;

namespace AbraqNurseryUI.Models.Gape
{
    public class GapeMaster
    {
        [JsonPropertyName("gapId")]
        public int GapId { get; set; }

        [JsonPropertyName("lineIdFK")]
        public int LineIdFK { get; set; }

        [JsonPropertyName("noOfTrees")]
        public int? NoOfTrees { get; set; }

        [JsonPropertyName("treeVariety")]
        public string? TreeVariety { get; set; }

        [JsonPropertyName("gapCode")]
        public string? GapCode { get; set; }

        [JsonPropertyName("isActive")]
        public int? IsActive { get; set; }

        [JsonPropertyName("remaks")]
        public string? Remaks { get; set; }

        // Additional properties for display
        [JsonPropertyName("lineCode")]
        public string? LineCode { get; set; }

        [JsonPropertyName("patchCode")]
        public string? PatchCode { get; set; }

        [JsonPropertyName("siteName")]
        public string? SiteName { get; set; }
    }
}
