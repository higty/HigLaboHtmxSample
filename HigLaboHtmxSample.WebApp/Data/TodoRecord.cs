namespace HigLaboHtmxSample.Data;

public class TodoRecord
{
    public Guid TodoId { get; set; }
    public string Title { get; set; } = "";
    public DateTimeOffset CreateTime { get; set; }
    public int Priority { get; set; } = 2;
    public DateOnly? DueDate { get; set; }
}
