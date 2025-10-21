using System.Text.Json.Serialization;

namespace DeepSeekChatApp.Models
{
    public class DeepSeekMessage
    {
        [JsonPropertyName("role")]
        public string Role { get; set; } = "user";
        
        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;
    }
}