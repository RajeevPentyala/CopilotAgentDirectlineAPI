namespace DirectLineConsoleApp
{
    /// <summary>
    /// Configuration settings for DirectLine API
    /// </summary>
    public class DirectLineSettings
    {
        public string Secret { get; set; } = string.Empty;
        public string BotFrameworkUri { get; set; } = string.Empty;
    }
}