using System.Text.Json.Serialization;

namespace AbraqNurseryUI.Models.Variety
{
    public class VarietyMaster
    {
        [JsonPropertyName("treeVarietyId")]
        public int TreeVarietyId { get; set; }

        [JsonPropertyName("treeVarietyName")]
        public string? TreeVarietyName { get; set; }

        [JsonPropertyName("isActive")]
        public int IsActive { get; set; }
    }
}
