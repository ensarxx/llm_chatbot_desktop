using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using LLMChatbot.Models;

namespace LLMChatbot.Services
{
    public enum LLMProvider
    {
        OpenAI,
        Gemini
    }

    public class LLMService
    {
        private readonly HttpClient _httpClient;
        private string _apiKey = string.Empty;
        private string _apiUrl = "https://api.openai.com/v1/chat/completions";
        private string _model = "gpt-3.5-turbo";
        private LLMProvider _provider = LLMProvider.OpenAI;
        private readonly List<ChatMessage> _conversationHistory = new();

        public LLMService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromMinutes(2);
        }

        public void SetApiKey(string apiKey)
        {
            _apiKey = apiKey;
            if (_provider == LLMProvider.OpenAI)
            {
                _httpClient.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", _apiKey);
            }
        }

        public void SetApiUrl(string url)
        {
            _apiUrl = url;
        }

        public void SetModel(string model)
        {
            _model = model;
        }

        public void SetProvider(LLMProvider provider)
        {
            _provider = provider;
            _httpClient.DefaultRequestHeaders.Authorization = null;
            
            if (provider == LLMProvider.OpenAI && !string.IsNullOrEmpty(_apiKey))
            {
                _httpClient.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", _apiKey);
            }
        }

        public LLMProvider GetProvider() => _provider;

        public void ClearHistory()
        {
            _conversationHistory.Clear();
        }

        public List<ChatMessage> GetHistory()
        {
            return _conversationHistory.ToList();
        }

        public async Task<string> SendMessageAsync(string userMessage)
        {
            if (string.IsNullOrEmpty(_apiKey))
            {
                return "Hata: API anahtarı ayarlanmamış. Lütfen Ayarlar menüsünden API anahtarınızı girin.";
            }

            try
            {
                // Kullanıcı mesajını geçmişe ekle
                _conversationHistory.Add(new ChatMessage("user", userMessage));

                string responseText;
                if (_provider == LLMProvider.Gemini)
                {
                    responseText = await SendGeminiRequestAsync();
                }
                else
                {
                    responseText = await SendOpenAIRequestAsync();
                }

                // Asistan yanıtını geçmişe ekle
                _conversationHistory.Add(new ChatMessage("assistant", responseText));

                return responseText;
            }
            catch (TaskCanceledException)
            {
                return "Hata: İstek zaman aşımına uğradı. Lütfen tekrar deneyin.";
            }
            catch (HttpRequestException ex)
            {
                return $"Bağlantı Hatası: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"Hata: {ex.Message}";
            }
        }

        private async Task<string> SendOpenAIRequestAsync()
        {
            var request = new ChatRequest
            {
                Model = _model,
                Messages = _conversationHistory.Select(m => new MessageRequest
                {
                    Role = m.Role,
                    Content = m.Content
                }).ToList(),
                Temperature = 0.7,
                MaxTokens = 1000
            };

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var json = JsonSerializer.Serialize(request, jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(_apiUrl, content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return $"API Hatası ({response.StatusCode}): {responseBody}";
            }

            var chatResponse = JsonSerializer.Deserialize<ChatResponse>(responseBody, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return chatResponse?.Choices?.FirstOrDefault()?.Message?.Content ?? "Yanıt alınamadı.";
        }

        private async Task<string> SendGeminiRequestAsync()
        {
            // Gemini API URL with API key - v1beta endpoint kullanıyoruz (1.5 modelleri için gerekli)
            var geminiUrl = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}";

            // Gemini formatında mesaj geçmişi oluştur
            var contents = _conversationHistory.Select(m => new
            {
                role = m.Role == "assistant" ? "model" : "user",
                parts = new[] { new { text = m.Content } }
            }).ToList();

            var geminiRequest = new
            {
                contents = contents,
                generationConfig = new
                {
                    temperature = 0.7,
                    maxOutputTokens = 1000
                }
            };

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var json = JsonSerializer.Serialize(geminiRequest, jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(geminiUrl, content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return $"Gemini API Hatası ({response.StatusCode}): {responseBody}";
            }

            var geminiResponse = JsonSerializer.Deserialize<GeminiResponse>(responseBody, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return geminiResponse?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text ?? "Yanıt alınamadı.";
        }
    }
}
