using AspnetHtmxTodoSample.Data;

namespace HigLaboHtmxSample.Data;

public static class DB
{
    public static async ValueTask<List<TodoRecord>> Todo_Get(bool? dueDateNotNull)
    {
        var sp = new Todo_Get_20250210();
        sp.DueDateNotNull = dueDateNotNull;
        var result = new List<TodoRecord>();
        foreach (var r in await sp.GetResultSetsAsync())
        {
            result.Add(new TodoRecord
            {
                TodoId = r.TodoId,
                Title = r.Title,
                CreateTime = r.CreateTime,
                Priority = r.Priority,
                DueDate = r.DueDate,
            });
        }
        return result;
    }
    public static async ValueTask<TodoRecord?> Todo_Get(Guid todoId)
    {
        var sp = new Todo_Get_By_TodoId_20250210();
        sp.TodoId = todoId;
        var r = await sp.GetFirstResultSetAsync();
        if (r == null) { return null; }
        return new TodoRecord
        {
            TodoId = r.TodoId,
            Title = r.Title,
            CreateTime = r.CreateTime,
            Priority = r.Priority,
            DueDate = r.DueDate,
        };
    }
}
