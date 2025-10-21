using System.Text.Json.Serialization;

namespace DeepSeekChatApp.Models
{
    public class ChatRequest
    {
        [JsonPropertyName("messages")]
        public List<DeepSeekMessage> Messages { get; set; } = new List<DeepSeekMessage>();
        
        [JsonPropertyName("stream")]
        public bool Stream { get; set; } = true;
        
        [JsonPropertyName("model")]
        public string Model { get; set; } = "deepseek-chat";
    }
}