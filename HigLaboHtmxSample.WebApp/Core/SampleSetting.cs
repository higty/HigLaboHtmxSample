namespace HigLaboHtmxSample.Core;

public class SampleSetting
{
    public string ConnectionString { get; set; } = "";
    public bool IsDatabaseConfigured => string.IsNullOrWhiteSpace(this.ConnectionString) == false;
}
