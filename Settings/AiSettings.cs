namespace GymAI.Api.Settings;

public class AiSettings
{
    public string Provider { get; set; } = "OpenAI";
    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "gpt-4o-mini";
    public string Endpoint { get; set; } = string.Empty;
    public bool UseMockWhenNoApiKey { get; set; } = true;
}
