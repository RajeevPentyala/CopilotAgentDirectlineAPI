using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace DirectLineConsoleApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("🤖 DirectLine Console App - Copilot Studio Integration");
            Console.WriteLine("=".PadRight(60, '='));

            try
            {
                // Step 1: Load configuration
                var configuration = LoadConfiguration();
                var settings = configuration.GetSection("DirectLineSettings").Get<DirectLineSettings>();

                if (settings == null || string.IsNullOrEmpty(settings.Secret))
                {
                    Console.WriteLine("❌ Error: Please configure your DirectLine secret in appsettings.json");
                    Console.WriteLine("   Replace 'YOUR_DIRECTLINE_SECRET_HERE' with your actual secret from Copilot Studio");
                    return;
                }

                Console.WriteLine($"🔧 Bot Framework URI: {settings.BotFrameworkUri}");
                Console.WriteLine($"🔑 Secret configured: {settings.Secret.Substring(0, 8)}...");
                Console.WriteLine();

                // Step 2: Initialize DirectLine API Client
                using var client = new DirectLineApiClient(settings);

                // Step 3: Generate DirectLine Token
                string tokenResponse = await client.GenerateTokenAsync();
                if (tokenResponse.StartsWith("Error") || tokenResponse.StartsWith("Exception"))
                {
                    Console.WriteLine($"❌ Token generation failed: {tokenResponse}");
                    return;
                }

                var tokenData = JsonConvert.DeserializeObject<TokenResponse>(tokenResponse);
                if (tokenData?.token == null)
                {
                    Console.WriteLine($"❌ Invalid token response: {tokenResponse}");
                    return;
                }

                Console.WriteLine($"🎫 Token: {tokenData.token.Substring(0, 20)}...");
                Console.WriteLine($"⏰ Expires in: {tokenData.expires_in} seconds");
                Console.WriteLine();

                // Step 4: Start Conversation
                string conversationResponse = await client.StartConversationAsync(tokenData.token);
                if (conversationResponse.StartsWith("Error") || conversationResponse.StartsWith("Exception"))
                {
                    Console.WriteLine($"❌ Conversation creation failed: {conversationResponse}");
                    return;
                }

                var conversationData = JsonConvert.DeserializeObject<ConversationResponse>(conversationResponse);
                if (conversationData?.conversationId == null)
                {
                    Console.WriteLine($"❌ Invalid conversation response: {conversationResponse}");
                    return;
                }

                Console.WriteLine($"💬 Conversation ID: {conversationData.conversationId}");
                Console.WriteLine();

                // Step 5: Interactive chat loop
                await RunChatLoop(client, tokenData.token, conversationData.conversationId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Unexpected error: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        /// <summary>
        /// Runs an interactive chat loop with the Copilot Studio agent
        /// </summary>
        private static async Task RunChatLoop(DirectLineApiClient client, string token, string conversationId)
        {
            Console.WriteLine("🎯 Chat Session Started!");
            Console.WriteLine("Type your questions (or 'quit' to exit):");
            Console.WriteLine("Suggested: 'What is copilot studio?'");
            Console.WriteLine("-".PadRight(50, '-'));

            while (true)
            {
                Console.Write("You: ");
                string? userInput = Console.ReadLine();

                if (string.IsNullOrEmpty(userInput) || userInput.ToLower() == "quit")
                {
                    Console.WriteLine("👋 Goodbye!");
                    break;
                }

                // Send message to bot
                string sendResponse = await client.SendMessageAsync(token, conversationId, userInput);
                if (sendResponse.StartsWith("Error") || sendResponse.StartsWith("Exception"))
                {
                    Console.WriteLine($"❌ Failed to send message: {sendResponse}");
                    continue;
                }

                // Wait and poll for bot responses (Copilot Studio may take time to respond)
                Console.WriteLine("⏳ Waiting for bot response...");
                bool gotResponse = false;
                
                for (int attempt = 1; attempt <= 5; attempt++)
                {
                    await Task.Delay(2000 * attempt); // Increasing delay: 2s, 4s, 6s, 8s, 10s
                    
                    string botResponse = await client.GetResponsesAsync(token, conversationId);
                    if (botResponse.StartsWith("Error") || botResponse.StartsWith("Exception"))
                    {
                        Console.WriteLine($"❌ Failed to get response (attempt {attempt}): {botResponse}");
                        continue;
                    }

                    // Check if we got new activities beyond our own message
                    dynamic? response = JsonConvert.DeserializeObject(botResponse);
                    if (response?.activities != null)
                    {
                        bool foundNewBotMessage = false;
                        foreach (var activity in response.activities)
                        {
                            if (activity.from?.id != "DirectLineConsoleApp" && activity.type == "message")
                            {
                                foundNewBotMessage = true;
                                break;
                            }
                        }
                        
                        if (foundNewBotMessage)
                        {
                            DisplayBotResponses(botResponse);
                            gotResponse = true;
                            break;
                        }
                    }
                    
                    if (attempt < 5)
                    {
                        Console.WriteLine($"⏳ Still waiting... (attempt {attempt}/5)");
                    }
                }
                
                if (!gotResponse)
                {
                    Console.WriteLine("⚠️ No response received after 5 attempts. The bot might still be processing.");
                }
                
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Displays bot responses in a user-friendly format
        /// </summary>
        private static void DisplayBotResponses(string responseJson)
        {
            try
            {
                dynamic? response = JsonConvert.DeserializeObject(responseJson);
                bool foundBotResponse = false;

                if (response?.activities != null)
                {
                    foreach (var activity in response.activities)
                    {
                        // Only show bot messages (not user messages)
                        if (activity.from?.id != "DirectLineConsoleApp" && activity.type == "message")
                        {
                            string botText = activity.text ?? "";
                            
                            // Check for text content
                            if (!string.IsNullOrEmpty(botText))
                            {
                                Console.WriteLine($"🤖 Bot: {botText}");
                                foundBotResponse = true;
                            }
                            
                            // Check for attachments or rich content
                            if (activity.attachments != null)
                            {
                                foreach (var attachment in activity.attachments)
                                {
                                    if (attachment.contentType == "application/vnd.microsoft.card.adaptive" && 
                                        attachment.content != null)
                                    {
                                        // Try to extract text from adaptive cards
                                        var cardContent = attachment.content;
                                        if (cardContent.body != null)
                                        {
                                            foreach (var bodyItem in cardContent.body)
                                            {
                                                if (bodyItem.type == "TextBlock" && bodyItem.text != null)
                                                {
                                                    Console.WriteLine($"🤖 Bot: {bodyItem.text}");
                                                    foundBotResponse = true;
                                                }
                                            }
                                        }
                                    }
                                    else if (attachment.content?.text != null)
                                    {
                                        Console.WriteLine($"🤖 Bot: {attachment.content.text}");
                                        foundBotResponse = true;
                                    }
                                }
                            }
                            
                            // Check for channelData with text
                            if (activity.channelData?.text != null)
                            {
                                Console.WriteLine($"🤖 Bot: {activity.channelData.text}");
                                foundBotResponse = true;
                            }
                        }
                    }
                }

                if (!foundBotResponse)
                {
                    Console.WriteLine("🤖 Bot: (Processing... try asking again or check the raw response below)");
                    Console.WriteLine($"📋 Raw Response Debug: {responseJson.Substring(0, Math.Min(500, responseJson.Length))}...");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error parsing bot response: {ex.Message}");
                Console.WriteLine($"📋 Raw response for debugging: {responseJson}");
            }
        }

        /// <summary>
        /// Loads configuration from appsettings.json
        /// </summary>
        private static IConfiguration LoadConfiguration()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            return builder.Build();
        }
    }
}
