namespace LLMChatbot.Models
{
    public class ChatMessage
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;

        public ChatMessage(string role, string content)
        {
            Role = role;
            Content = content;
            Timestamp = DateTime.Now;
        }
    }

    public class ChatRequest
    {
        public string Model { get; set; } = "gpt-3.5-turbo";
        public List<MessageRequest> Messages { get; set; } = new();
        public double Temperature { get; set; } = 0.7;
        public int MaxTokens { get; set; } = 1000;
    }

    public class MessageRequest
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    public class ChatResponse
    {
        public List<Choice>? Choices { get; set; }
    }

    public class Choice
    {
        public ResponseMessage? Message { get; set; }
    }

    public class ResponseMessage
    {
        public string? Role { get; set; }
        public string? Content { get; set; }
    }

    // Gemini API Response Models
    public class GeminiResponse
    {
        public List<GeminiCandidate>? Candidates { get; set; }
    }

    public class GeminiCandidate
    {
        public GeminiContent? Content { get; set; }
    }

    public class GeminiContent
    {
        public List<GeminiPart>? Parts { get; set; }
        public string? Role { get; set; }
    }

    public class GeminiPart
    {
        public string? Text { get; set; }
    }
}
