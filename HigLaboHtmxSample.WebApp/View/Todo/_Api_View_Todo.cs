using HigLaboHtmxSample.Data;

namespace HigLaboHtmxSample.Core;

public static class Api_View_Todo
{
    public static void MapViewTodo(this WebApplication app)
    {
        app.MapPost("/View/TodoListPanel", TodoListPanel);
    }
    public class TodoListPanelParameter
    {
        public bool? DueDateNotNull { get; set; }
    }
    private static async ValueTask TodoListPanel(SampleHttpContext context, SampleSetting setting)
    {
        var p = await context.CreateFromBody<TodoListPanelParameter>();
        if (await context.ValidateDatabaseSetting(setting) == false) { return; }
        var model = await DB.Todo_Get(p.DueDateNotNull);
        await context.WriteHtmlAsync("/View/Todo/TodoListPanel.cshtml", model);
    }
}
