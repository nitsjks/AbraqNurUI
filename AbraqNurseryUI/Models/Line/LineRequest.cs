using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AbraqNurseryUI.Models.Line
{
    public class LineRequest
    {
        [JsonPropertyName("lineId")]
        public int LineId { get; set; }

        [Required(ErrorMessage = "Patch is required")]
        public int PatchIdFK { get; set; }

        [Required(ErrorMessage = "Line Code is required")]
        [Display(Name = "Line Code")]
        public string LineCode { get; set; } = string.Empty;

        public int IsActive { get; set; } = 1;

        [Display(Name = "Remarks")]
        public string? Remaks { get; set; }
    }
}
