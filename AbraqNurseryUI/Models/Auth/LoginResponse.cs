using System.Text.Json.Serialization;

namespace AbraqNurseryUI.Models.Auth
{
    public class LoginResponse
    {
        [JsonPropertyName("isSuccess")]
        public bool IsSuccess { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; }

        [JsonPropertyName("status")]
        public int Status { get; set; }

        [JsonPropertyName("data")]
        public LoginResponseData? ResponseData { get; set; }
    }

    public class LoginResponseData
    {
        [JsonPropertyName("userID")]
        public int UserId { get; set; }

        [JsonPropertyName("fullName")]
        public string? UserFullName { get; set; }

        [JsonPropertyName("username")]
        public string? UserName { get; set; }

        [JsonPropertyName("email")]
        public string? UserEmail { get; set; }

        [JsonPropertyName("phone")]
        public string? UserPhoneNo { get; set; }

        [JsonPropertyName("token")]
        public string? Token { get; set; }

        [JsonPropertyName("userTypeID")]
        public int UserTypeId { get; set; }
    }
}
