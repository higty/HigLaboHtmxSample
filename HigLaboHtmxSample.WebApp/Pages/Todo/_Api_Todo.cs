using AspnetHtmxTodoSample.Data;
using HigLaboHtmxSample.Data;
using HigLaboHtmxSample.UI;

namespace HigLaboHtmxSample.Core;

public static class Api_Todo
{
    public static void MapPageTodo(this WebApplication app)
    {
        app.MapGet("/", PageTodoList);
        app.MapGet("/todo", PageTodoList);
        app.MapGet("/todo/add", PageTodoAdd);
        app.MapGet("/todo/{todoId:guid}/edit", PageTodoEdit);
        app.MapPost("/api/todo/add", ApiTodoAdd);
        app.MapPost("/api/todo/edit", ApiTodoEdit);
        app.MapPost("/api/todo/delete", ApiTodoDelete);
    }
    private static async ValueTask PageTodoList(SampleHttpContext context)
    {
        await context.WriteHtmlAsync("/Pages/Todo/TodoList.cshtml");
    }
    private static async ValueTask PageTodoAdd(SampleHttpContext context)
    {
        var model = new TodoEditPanel();
        model.EditMode = RecordEditMode.Add;
        await context.WriteHtmlAsync("/Pages/Todo/TodoEdit.cshtml", model);
    }
    private static async ValueTask PageTodoEdit(SampleHttpContext context, SampleSetting setting, Guid todoId)
    {
        if (await context.ValidateDatabaseSetting(setting) == false) { return; }
        var r = await DB.Todo_Get(todoId);
        if (r == null)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.WriteHtmlAsync("/Pages/Todo/TodoNotFound.cshtml");
            return;
        }
        var model = new TodoEditPanel();
        model.EditMode = RecordEditMode.Edit;
        model.Record = r;
        await context.WriteHtmlAsync("/Pages/Todo/TodoEdit.cshtml", model);
    }

    public class ApiTodoAddParameter
    {
        public string Title { get; set; } = "";
        public int? Priority { get; set; }
        public DateOnly? DueDate { get; set; }
    }
    private static async ValueTask ApiTodoAdd(SampleHttpContext context, SampleSetting setting)
    {
        var p = await context.CreateFromBody<ApiTodoAddParameter>();
        var model = new TodoEditPanel();
        model.EditMode = RecordEditMode.Add;
        model.Record.Title = (p.Title ?? "").Trim();
        model.Record.Priority = p.Priority ?? 0;
        model.Record.DueDate = p.DueDate;
        if (model.Record.Title.Length == 0 || model.Record.Title.Length > 128)
        {
            model.InputErrors[nameof(p.Title)] = "タイトルを1～128文字で入力してください。";
        }
        if (p.Priority is not (>= 1 and <= 3))
        {
            model.InputErrors[nameof(p.Priority)] = "優先度を選択してください。";
        }
        if (model.InputErrors.Count > 0)
        {
            await context.WriteHtmlAsync("/View/Todo/TodoEditPanel.cshtml", model);
            return;
        }
        if (setting.IsDatabaseConfigured == false)
        {
            model.MessageText = "READMEの手順でSQLを適用し、C:\\DevConfig\\aspnet-htmx-todo-sample-config.jsonのConnectionStringを設定してください。";
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            await context.WriteHtmlAsync("/View/Todo/TodoEditPanel.cshtml", model);
            return;
        }

        var sp = new Todo_Add_20250210();
        sp.TodoId = Guid.NewGuid();
        sp.Title = model.Record.Title;
        sp.CreateTime = DateTimeOffset.Now;
        sp.Priority = p.Priority;
        sp.DueDate = p.DueDate;
        await sp.ExecuteNonQueryAsync();
        context.Response.Headers["HX-Redirect"] = "/todo";
        context.Response.StatusCode = StatusCodes.Status204NoContent;
    }

    public class ApiTodoEditParameter
    {
        public Guid TodoId { get; set; }
        public string Title { get; set; } = "";
        public int? Priority { get; set; }
        public DateOnly? DueDate { get; set; }
    }
    private static async ValueTask ApiTodoEdit(SampleHttpContext context, SampleSetting setting)
    {
        var p = await context.CreateFromBody<ApiTodoEditParameter>();
        var model = new TodoEditPanel();
        model.EditMode = RecordEditMode.Edit;
        model.Record.TodoId = p.TodoId;
        model.Record.Title = (p.Title ?? "").Trim();
        model.Record.Priority = p.Priority ?? 0;
        model.Record.DueDate = p.DueDate;
        if (model.Record.Title.Length == 0 || model.Record.Title.Length > 128)
        {
            model.InputErrors[nameof(p.Title)] = "タイトルを1～128文字で入力してください。";
        }
        if (p.Priority is not (>= 1 and <= 3))
        {
            model.InputErrors[nameof(p.Priority)] = "優先度を選択してください。";
        }
        if (p.TodoId == Guid.Empty)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }
        if (model.InputErrors.Count > 0)
        {
            await context.WriteHtmlAsync("/View/Todo/TodoEditPanel.cshtml", model);
            return;
        }
        if (setting.IsDatabaseConfigured == false)
        {
            model.MessageText = "READMEの手順でSQLを適用し、C:\\DevConfig\\aspnet-htmx-todo-sample-config.jsonのConnectionStringを設定してください。";
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            await context.WriteHtmlAsync("/View/Todo/TodoEditPanel.cshtml", model);
            return;
        }

        var sp = new Todo_Edit_20250210();
        sp.TodoId = p.TodoId;
        sp.Title = model.Record.Title;
        sp.Priority = p.Priority;
        sp.DueDate = p.DueDate;
        var affectedRows = await sp.ExecuteNonQueryAsync();
        if (affectedRows == 0)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            context.Response.ContentType = "text/html; charset=utf-8";
            context.Response.Headers["HX-Retarget"] = "[request-message-panel]";
            context.Response.Headers["HX-Reswap"] = "innerHTML";
            await context.Response.WriteAsync("<p class=\"message error\" role=\"alert\">Todoが見つかりません。一覧へ戻って確認してください。</p>");
            return;
        }
        context.Response.Headers["HX-Redirect"] = "/todo";
        context.Response.StatusCode = StatusCodes.Status204NoContent;
    }

    public class ApiTodoDeleteParameter
    {
        public Guid TodoId { get; set; }
    }
    private static async ValueTask ApiTodoDelete(SampleHttpContext context, SampleSetting setting)
    {
        var p = await context.CreateFromBody<ApiTodoDeleteParameter>();
        if (p.TodoId == Guid.Empty)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }
        if (await context.ValidateDatabaseSetting(setting) == false) { return; }
        var sp = new Todo_Delete_20250210();
        sp.TodoId = p.TodoId;
        var affectedRows = await sp.ExecuteNonQueryAsync();
        if (affectedRows == 0)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            context.Response.ContentType = "text/html; charset=utf-8";
            context.Response.Headers["HX-Retarget"] = "[request-message-panel]";
            context.Response.Headers["HX-Reswap"] = "innerHTML";
            await context.Response.WriteAsync("<p class=\"message error\" role=\"alert\">Todoが見つかりません。一覧へ戻って確認してください。</p>");
            return;
        }
        context.Response.Headers["HX-Redirect"] = "/todo";
        context.Response.StatusCode = StatusCodes.Status204NoContent;
    }
}
