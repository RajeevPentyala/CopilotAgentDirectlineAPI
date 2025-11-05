using Microsoft.Bot.Connector.DirectLine;

namespace DirectLineConsoleApp
{
    /// <summary>
    /// Simplified client for interacting with DirectLine API using Microsoft's official client library
    /// </summary>
    public class DirectLineApiClient : IDisposable
    {
        private readonly DirectLineClient _client;
        private readonly DirectLineSettings _settings;
        private Conversation? _conversation;

        public DirectLineApiClient(DirectLineSettings settings)
        {
            _settings = settings;
            _client = new DirectLineClient(_settings.Secret);
        }

        /// <summary>
        /// Starts a conversation using the official DirectLine client library
        /// </summary>
        /// <returns>The conversation object</returns>
        public async Task<Conversation> StartConversationAsync()
        {
            try
            {
                Console.WriteLine("🔑 Starting DirectLine conversation...");
                _conversation = await _client.Conversations.StartConversationAsync();
                Console.WriteLine($"✅ Conversation started successfully - ID: {_conversation.ConversationId}");
                return _conversation;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to start conversation: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Sends a message to the bot using the official DirectLine client library
        /// </summary>
        /// <param name="message">Message text to send</param>
        /// <returns>ResourceResponse containing the activity ID</returns>
        public async Task<ResourceResponse> SendMessageAsync(string message)
        {
            try
            {
                if (_conversation == null)
                    throw new InvalidOperationException("No active conversation. Call StartConversationAsync first.");

                Console.WriteLine($"📤 Sending message: '{message}'");

                var activity = new Activity
                {
                    Type = ActivityTypes.Message,
                    From = new ChannelAccount { Id = "DirectLineConsoleApp", Name = "Console User" },
                    Text = message
                };

                var response = await _client.Conversations.PostActivityAsync(_conversation.ConversationId, activity);
                Console.WriteLine("✅ Message sent successfully");
                return response;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to send message: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Gets responses from the bot using the official DirectLine client library
        /// </summary>
        /// <param name="watermark">Optional watermark for retrieving new activities</param>
        /// <returns>ActivitySet containing bot responses</returns>
        public async Task<ActivitySet> GetResponsesAsync(string? watermark = null)
        {
            try
            {
                if (_conversation == null)
                    throw new InvalidOperationException("No active conversation. Call StartConversationAsync first.");

                Console.WriteLine("📥 Getting bot responses...");
                var activitySet = await _client.Conversations.GetActivitiesAsync(_conversation.ConversationId, watermark);
                Console.WriteLine("✅ Responses received successfully");
                return activitySet;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to get responses: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Gets the current conversation ID
        /// </summary>
        public string? ConversationId => _conversation?.ConversationId;

        /// <summary>
        /// Disposes the DirectLine client
        /// </summary>
        public void Dispose()
        {
            _client?.Dispose();
        }
    }
}