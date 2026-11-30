namespace HigLaboHtmxSample.Core;

public class SampleSetting
{
    public const string ConfigFilePath = @"C:\DevConfig\aspnet-htmx-todo-sample-config.json";

    public string ConnectionString { get; set; } = "";
    public bool IsDatabaseConfigured => string.IsNullOrWhiteSpace(this.ConnectionString) == false;
}
