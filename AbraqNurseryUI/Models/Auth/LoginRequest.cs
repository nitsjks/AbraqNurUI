using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AbraqNurseryUI.Models.Auth
{
    public class LoginRequest
    {
        [Required]
        [Display(Name = "Username")]
        [JsonPropertyName("username")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        [JsonPropertyName("password")]
        public string UserPassword { get; set; } = string.Empty;

        [JsonPropertyName("ipAddress")]
        public string IpAddress { get; set; } = "NA";
    }
}
