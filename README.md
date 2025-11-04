# Copilot Studio DirectLine API Console Application

A C# console application that demonstrates how to integrate with Microsoft Copilot Studio agents using the DirectLine API. This project provides a complete example of external bot communication, allowing you to programmatically interact with Copilot Studio agents from custom applications.

## 🤖 What is DirectLine?

**DirectLine** is Microsoft's REST API that allows external applications to communicate with bots and AI agents. Think of it as a "phone line" between your custom application and your Copilot Studio agent. Instead of users chatting through the web interface, your application can send messages and receive responses programmatically, enabling you to integrate AI capabilities into any system, website, or workflow.

## 🚀 Features

- **DirectLine API Integration** - Complete implementation of DirectLine API communication
- **Token Management** - Secure authentication using DirectLine secrets
- **Conversation Handling** - Start conversations and manage message flow
- **Interactive Chat** - Console-based chat interface with your Copilot Studio agent
- **Response Parsing** - Handles various response formats including text and rich content
- **Error Handling** - Comprehensive error handling and retry logic
- **Async Operations** - Non-blocking HTTP operations for better performance

## 🛠️ Prerequisites

- .NET 9.0 or later
- A Copilot Studio agent with DirectLine channel enabled
- DirectLine secret from your Copilot Studio agent

## 📦 Dependencies

- `Newtonsoft.Json` - JSON serialization/deserialization
- `Microsoft.Extensions.Configuration` - Configuration management
- `Microsoft.Extensions.Configuration.Json` - JSON configuration provider
- `Microsoft.Extensions.Configuration.Binder` - Configuration binding

## 🔧 Setup

> ⚠️ **Security Notice**: This repository uses `appsettings.template.json` as a template. You must create your own `appsettings.json` file with your actual DirectLine secret. The actual `appsettings.json` file is excluded from version control for security.

1. **Clone the repository**
   ```bash
   git clone https://github.com/RajeevPentyala/CopilotAgentDirectlineAPI.git
   cd CopilotAgentDirectlineAPI
   ```

2. **Create your configuration file**
   ```bash
   # Navigate to the DirectLineConsoleApp directory
   cd DirectLineConsoleApp
   
   # Copy the template to create your actual config file
   copy appsettings.template.json appsettings.json
   ```

3. **Get your DirectLine secret from Copilot Studio**
   - Open your Copilot Studio agent
   - Go to **Settings** > **Security** > **Web channel security**
   - Copy either **Secret 1** or **Secret 2**
   
   📖 **Reference**: [Configure DirectLine channel in Copilot Studio](https://docs.microsoft.com/en-us/microsoft-copilot-studio/publication-connect-bot-to-custom-application)

4. **Configure your DirectLine secret**
   - Open the newly created `appsettings.json` file
   - Replace `YOUR_DIRECTLINE_SECRET_HERE` with your actual DirectLine secret from Copilot Studio
   ```json
   {
     "DirectLineSettings": {
       "Secret": "E7zYvyyqJ0176G4EH8M95ttrV1VbCX45ZmWUjS4bfLf...",
       "BotFrameworkUri": "https://directline.botframework.com"
     }
   }
   ```

   ⚠️ **Important**: The `appsettings.json` file is excluded from version control to protect your secret!

## 🏃‍♂️ Running the Application

```bash
cd DirectLineConsoleApp
dotnet build
dotnet run
```

## 💬 Usage

1. The application will start and display connection information
2. Once connected, you can type messages to chat with your Copilot Studio agent
3. Type `quit` to exit the application

### Example Session
```
🤖 DirectLine Console App - Copilot Studio Integration
============================================================
🔧 Bot Framework URI: https://directline.botframework.com
🔑 Secret configured: E7zYvyyq...

🔑 Generating DirectLine token...
✅ Token generated successfully
🎫 Token: ABC123DEF456...
⏰ Expires in: 1800 seconds

💬 Starting conversation...
✅ Conversation started successfully
💬 Conversation ID: 12345-67890-abcdef

🎯 Chat Session Started!
Type your questions (or 'quit' to exit):
Suggested: 'What is copilot studio?'
--------------------------------------------------
You: What is copilot studio?
📤 Sending message: 'What is copilot studio?'
✅ Message sent successfully
⏳ Waiting for bot response...
📥 Getting bot responses...
✅ Responses received successfully
🤖 Bot: Copilot Studio is a low-code platform for building AI agents...
```

## 📁 Project Structure

```
DirectLineConsoleApp/
├── Program.cs                    # Main application logic
├── DirectLineApiClient.cs        # DirectLine API wrapper
├── DirectLineSettings.cs         # Configuration model
├── DirectLineConsoleApp.csproj   # Project file
├── appsettings.template.json     # Configuration template (safe to commit)
├── appsettings.json             # Your actual config (excluded from Git)
└── README.md                     # This file
```

**Note**: The `appsettings.json` file will only exist after you create it from the template.

## 🔐 Security Notes

- **Never commit your actual DirectLine secrets** to version control
- The `.gitignore` file excludes `appsettings.json` to prevent accidental commits
- Use environment variables or Azure Key Vault for production deployments
- DirectLine tokens expire (typically 30 minutes) - implement refresh logic for long-running applications

## 🎯 Key Components

### DirectLineApiClient
- `GenerateTokenAsync()` - Gets DirectLine token using secret
- `StartConversationAsync()` - Initiates conversation with bot
- `SendMessageAsync()` - Sends messages to the bot
- `GetResponsesAsync()` - Retrieves bot responses

### Program.cs
- Configuration loading and validation
- Interactive chat loop
- Response parsing and display
- Error handling and logging

## 🔄 DirectLine API Flow

1. **Authentication** - Use DirectLine secret to get token
2. **Start Conversation** - Create conversation session
3. **Send Message** - Post user message to conversation
4. **Poll for Responses** - Retrieve bot responses
5. **Parse Responses** - Extract and display bot messages

## 🚀 Next Steps

This project provides a foundation for more advanced scenarios:

- **File Uploads** - Send documents to your agent
- **Rich Content** - Handle adaptive cards and attachments
- **User Authentication** - Implement OAuth flows
- **Webhooks** - Real-time message notifications
- **Integration** - Embed in web applications or services

## 🤝 Contributing

Feel free to submit issues, fork the repository, and create pull requests for any improvements.

## 📄 License

This project is provided as-is for educational and demonstration purposes.

## 🔗 Related Links

- [Microsoft Copilot Studio Documentation](https://docs.microsoft.com/en-us/microsoft-copilot-studio/)
- [DirectLine API Reference](https://docs.microsoft.com/en-us/azure/bot-service/rest-api/bot-framework-rest-direct-line-3-0-concepts)
- [Bot Framework Documentation](https://docs.microsoft.com/en-us/azure/bot-service/)

---
Created with ❤️ for the Copilot Studio community