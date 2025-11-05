using Microsoft.Extensions.Configuration;
using Microsoft.Bot.Connector.DirectLine;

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

                // Step 3: Start Conversation (Token generation is handled internally)
                var conversation = await client.StartConversationAsync();
                Console.WriteLine($"💬 Conversation ID: {conversation.ConversationId}");
                Console.WriteLine();

                // Step 4: Interactive chat loop
                await RunChatLoop(client);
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
        private static async Task RunChatLoop(DirectLineApiClient client)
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

                try
                {
                    // Send message to bot
                    await client.SendMessageAsync(userInput);

                    // Wait and poll for bot responses (Copilot Studio may take time to respond)
                    Console.WriteLine("⏳ Waiting for bot response...");
                    bool gotResponse = false;
                    string? lastWatermark = null;
                    
                    for (int attempt = 1; attempt <= 5; attempt++)
                    {
                        await Task.Delay(2000 * attempt); // Increasing delay: 2s, 4s, 6s, 8s, 10s
                        
                        var activitySet = await client.GetResponsesAsync(lastWatermark);
                        lastWatermark = activitySet.Watermark;

                        // Check if we got new bot messages
                        var botActivities = activitySet.Activities?
                            .Where(a => a.From?.Id != "DirectLineConsoleApp" && a.Type == ActivityTypes.Message)
                            .ToList();

                        if (botActivities?.Any() == true)
                        {
                            DisplayBotResponses(botActivities);
                            gotResponse = true;
                            break;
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
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error during conversation: {ex.Message}");
                }
                
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Displays bot responses in a user-friendly format
        /// </summary>
        private static void DisplayBotResponses(IList<Activity> activities)
        {
            try
            {
                bool foundBotResponse = false;

                foreach (var activity in activities)
                {
                    // Check for text content
                    if (!string.IsNullOrEmpty(activity.Text))
                    {
                        Console.WriteLine($"🤖 Bot: {activity.Text}");
                        foundBotResponse = true;
                    }
                    
                    // Check for attachments or rich content
                    if (activity.Attachments?.Any() == true)
                    {
                        foreach (var attachment in activity.Attachments)
                        {
                            if (attachment.ContentType == "application/vnd.microsoft.card.adaptive")
                            {
                                // For adaptive cards, we could parse the JSON content
                                // For simplicity, just show that there's card content
                                Console.WriteLine($"🤖 Bot: [Adaptive Card content - {attachment.Name ?? "Card"}]");
                                foundBotResponse = true;
                            }
                            else if (!string.IsNullOrEmpty(attachment.ContentUrl))
                            {
                                Console.WriteLine($"🤖 Bot: [Attachment: {attachment.Name ?? attachment.ContentType}]");
                                foundBotResponse = true;
                            }
                        }
                    }
                    
                    // Check for suggested actions
                    if (activity.SuggestedActions?.Actions?.Any() == true)
                    {
                        Console.WriteLine("🤖 Bot suggested actions:");
                        foreach (var action in activity.SuggestedActions.Actions)
                        {
                            Console.WriteLine($"   • {action.Title}");
                        }
                        foundBotResponse = true;
                    }
                }

                if (!foundBotResponse)
                {
                    Console.WriteLine("🤖 Bot: (Processing... the bot might still be thinking)");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error displaying bot response: {ex.Message}");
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
