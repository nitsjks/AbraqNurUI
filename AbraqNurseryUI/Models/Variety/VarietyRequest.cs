using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AbraqNurseryUI.Models.Variety
{
    public class VarietyRequest
    {
        [Required(ErrorMessage = "Variety name is required")]
        [JsonPropertyName("treeVarietyName")]
        public string? TreeVarietyName { get; set; }

        [JsonPropertyName("isActive")]
        public int IsActive { get; set; } = 1;
    }
}
