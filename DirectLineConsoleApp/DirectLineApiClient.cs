using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace DirectLineConsoleApp
{
    /// <summary>
    /// Client for interacting with DirectLine API based on the plugin patterns
    /// </summary>
    public class DirectLineApiClient : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly DirectLineSettings _settings;

        public DirectLineApiClient(DirectLineSettings settings)
        {
            _settings = settings;
            _httpClient = new HttpClient();
        }

        /// <summary>
        /// Generates a DirectLine token using the secret (based on GenerateDirectLineTokenFromSecretAsync from plugin)
        /// </summary>
        /// <returns>The token response as JSON string</returns>
        public async Task<string> GenerateTokenAsync()
        {
            try
            {
                Console.WriteLine("🔑 Generating DirectLine token...");
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _settings.Secret);
                
                HttpResponseMessage response = await _httpClient.PostAsync(
                    $"{_settings.BotFrameworkUri}/v3/directline/tokens/generate", null);

                if (response.IsSuccessStatusCode)
                {
                    string tokenResponse = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("✅ Token generated successfully");
                    return tokenResponse;
                }
                
                string errorResponse = await response.Content.ReadAsStringAsync();
                return $"Error: {response.StatusCode} - {response.ReasonPhrase}\\nResponse:\\n{errorResponse}";
            }
            catch (Exception ex)
            {
                return $"Exception: {ex.Message}";
            }
        }

        /// <summary>
        /// Initiates a conversation (based on InitiateConversationAsync from plugin)
        /// </summary>
        /// <param name="token">DirectLine token</param>
        /// <returns>Conversation response as JSON string</returns>
        public async Task<string> StartConversationAsync(string token)
        {
            try
            {
                Console.WriteLine("💬 Starting conversation...");
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                
                HttpResponseMessage response = await _httpClient.PostAsync(
                    $"{_settings.BotFrameworkUri}/v3/directline/conversations", null);

                if (response.IsSuccessStatusCode)
                {
                    string conversationResponse = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("✅ Conversation started successfully");
                    return conversationResponse;
                }
                
                string errorResponse = await response.Content.ReadAsStringAsync();
                return $"Error: {response.StatusCode} - {response.ReasonPhrase}\\nResponse:\\n{errorResponse}";
            }
            catch (Exception ex)
            {
                return $"Exception: {ex.Message}";
            }
        }

        /// <summary>
        /// Sends a message to the bot (based on SendMessageOrEventAsync from plugin)
        /// </summary>
        /// <param name="token">DirectLine token</param>
        /// <param name="conversationId">Conversation ID</param>
        /// <param name="message">Message to send</param>
        /// <returns>Send message response as JSON string</returns>
        public async Task<string> SendMessageAsync(string token, string conversationId, string message)
        {
            try
            {
                Console.WriteLine($"📤 Sending message: '{message}'");
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                // Create the message payload
                var messagePayload = new
                {
                    type = "message",
                    from = new
                    {
                        id = "DirectLineConsoleApp",
                        name = "Console User"
                    },
                    text = message
                };

                string body = JsonConvert.SerializeObject(messagePayload);
                StringContent content = new StringContent(body, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(
                    $"{_settings.BotFrameworkUri}/v3/directline/conversations/{conversationId}/activities",
                    content);

                if (response.IsSuccessStatusCode)
                {
                    string sendResponse = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("✅ Message sent successfully");
                    return sendResponse;
                }
                
                string errorResponse = await response.Content.ReadAsStringAsync();
                return $"Error: {response.StatusCode} - {response.ReasonPhrase}\\nResponse:\\n{errorResponse}";
            }
            catch (Exception ex)
            {
                return $"Exception: {ex.Message}";
            }
        }

        /// <summary>
        /// Gets responses from the bot (based on GetResponseAsync from plugin)
        /// </summary>
        /// <param name="token">DirectLine token</param>
        /// <param name="conversationId">Conversation ID</param>
        /// <returns>Bot responses as JSON string</returns>
        public async Task<string> GetResponsesAsync(string token, string conversationId)
        {
            try
            {
                Console.WriteLine("📥 Getting bot responses...");
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                HttpResponseMessage response = await _httpClient.GetAsync(
                    $"{_settings.BotFrameworkUri}/v3/directline/conversations/{conversationId}/activities");

                if (response.IsSuccessStatusCode)
                {
                    string botResponse = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("✅ Responses received successfully");
                    return botResponse;
                }
                
                string errorResponse = await response.Content.ReadAsStringAsync();
                return $"Error: {response.StatusCode} - {response.ReasonPhrase}\\nResponse:\\n{errorResponse}";
            }
            catch (Exception ex)
            {
                return $"Exception: {ex.Message}";
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }

    /// <summary>
    /// Response models for DirectLine API (simplified versions)
    /// </summary>
    public class TokenResponse
    {
        public string? conversationId { get; set; }
        public string? token { get; set; }
        public int expires_in { get; set; }
    }

    public class ConversationResponse
    {
        public string? conversationId { get; set; }
        public string? token { get; set; }
        public int expires_in { get; set; }
    }

    public class ActivityResponse
    {
        public string? activities { get; set; }
        public string? watermark { get; set; }
    }
}