using HigLabo.Web;
using Newtonsoft.Json;

namespace HigLaboHtmxSample.Core;

public class SampleHttpContext(IHttpContextAccessor accessor, RazorRenderer renderer)
{
    public HttpRequest Request => accessor.HttpContext!.Request;
    public HttpResponse Response => accessor.HttpContext!.Response;

    public async ValueTask<T> CreateFromBody<T>() where T : class, new()
    {
        using var reader = new StreamReader(this.Request.Body);
        var json = await reader.ReadToEndAsync(this.Request.HttpContext.RequestAborted);
        return JsonConvert.DeserializeObject<T>(json) ?? throw new JsonSerializationException("Request body is required.");
    }
    public async ValueTask WriteHtmlAsync(string viewName)
    {
        await renderer.WriteHtmlAsync(viewName);
    }
    public async ValueTask WriteHtmlAsync<T>(string viewName, T model)
    {
        await renderer.WriteHtmlAsync(viewName, model);
    }
    public async ValueTask<bool> ValidateDatabaseSetting(SampleSetting setting)
    {
        if (setting.IsDatabaseConfigured) { return true; }
        this.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        if (this.Request.Path.StartsWithSegments("/api"))
        {
            this.Response.Headers["HX-Retarget"] = "[request-message-panel]";
            this.Response.Headers["HX-Reswap"] = "innerHTML";
        }
        this.Response.ContentType = "text/html; charset=utf-8";
        await this.Response.WriteAsync("<p class=\"message\" role=\"status\">READMEの手順でSQLを適用し、C:\\DevConfig\\aspnet-htmx-todo-sample-config.jsonのConnectionStringを設定してください。</p>");
        return false;
    }
}
