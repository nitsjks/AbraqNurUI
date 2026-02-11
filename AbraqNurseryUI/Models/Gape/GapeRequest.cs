using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AbraqNurseryUI.Models.Gape
{
    public class GapeRequest
    {
        [JsonPropertyName("gapId")]
        public int GapId { get; set; }

        [Required(ErrorMessage = "Line is required")]
        [JsonPropertyName("lineIdFK")]
        public int LineIdFK { get; set; }

        [Required(ErrorMessage = "Number of trees is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Number of trees must be at least 1")]
        [JsonPropertyName("noOfTrees")]
        public int NoOfTrees { get; set; }

        [Required(ErrorMessage = "Tree variety is required")]
        [JsonPropertyName("treeVariety")]
        public string? TreeVariety { get; set; }

        [Required(ErrorMessage = "Gap code is required")]
        [JsonPropertyName("gapCode")]
        public string? GapCode { get; set; }

        [JsonPropertyName("isActive")]
        public int IsActive { get; set; } = 1;

        [JsonPropertyName("remaks")]
        public string? Remaks { get; set; }
    }
}
