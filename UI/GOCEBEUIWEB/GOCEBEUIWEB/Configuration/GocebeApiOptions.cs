namespace GOCEBEUIWEB.Configuration;

public class GocebeApiOptions
{
    public const string SectionName = "GocebeApi";
    public string BaseUrl { get; set; } = "https://localhost:7283";
    public int TimeoutSeconds { get; set; } = 30;
}
