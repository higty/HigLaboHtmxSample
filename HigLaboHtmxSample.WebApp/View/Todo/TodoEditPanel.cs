using HigLaboHtmxSample.Core;
using HigLaboHtmxSample.Data;

namespace HigLaboHtmxSample.UI;

public class TodoEditPanel
{
    public string MessageText { get; set; } = "";
    public RecordEditMode EditMode { get; set; }
    public TodoRecord Record { get; set; } = new();
    public Dictionary<string, string> InputErrors { get; } = new();
}
