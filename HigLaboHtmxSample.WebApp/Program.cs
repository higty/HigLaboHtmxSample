using HigLabo.Data;
using HigLabo.DbSharp;
using HigLabo.Web;
using HigLaboHtmxSample.Core;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configJson = File.ReadAllText(SampleSetting.ConfigFilePath);
var setting = System.Text.Json.JsonSerializer.Deserialize<SampleSetting>(configJson)
    ?? throw new InvalidOperationException($"設定ファイルを読み込めません: {SampleSetting.ConfigFilePath}");
services.AddSingleton(setting);
services.AddRazorPages();
services.AddHttpContextAccessor();
services.AddScoped<RazorRenderer>();
services.AddScoped<SampleHttpContext>();
services.AddAntiforgery(options =>
{
    options.HeaderName = "RequestVerificationToken";
});
StoredProcedure.DatabaseFactory.SetCreateDatabaseMethod("DefaultDatabaseKey",
    () => new SqlServerDatabase(setting.ConnectionString));

var app = builder.Build();
app.UseStaticFiles();
app.Use(async (httpContext, next) =>
{
    try
    {
        if (HttpMethods.IsPost(httpContext.Request.Method))
        {
            var antiforgery = httpContext.RequestServices.GetRequiredService<IAntiforgery>();
            await antiforgery.ValidateRequestAsync(httpContext);
        }
        await next();
    }
    catch (Exception ex) when (ex is AntiforgeryValidationException or JsonException or SqlException)
    {
        app.Logger.LogError(ex, "Request failed: {Path}", httpContext.Request.Path);
        httpContext.Response.StatusCode = ex is SqlException
            ? StatusCodes.Status503ServiceUnavailable
            : StatusCodes.Status400BadRequest;
        httpContext.Response.ContentType = "text/html; charset=utf-8";
        if (httpContext.Request.Path.StartsWithSegments("/api"))
        {
            httpContext.Response.Headers["HX-Retarget"] = "[request-message-panel]";
            httpContext.Response.Headers["HX-Reswap"] = "innerHTML";
        }
        var message = ex switch
        {
            AntiforgeryValidationException => "画面の有効期限が切れました。再読み込みしてから操作してください。",
            JsonException => "入力形式が正しくありません。優先度と期限を確認してください。",
            _ => "データベースに接続できません。接続文字列とSQLの適用状況を確認してください。",
        };
        await httpContext.Response.WriteAsync($"<p class=\"message error\" role=\"alert\">{message}</p>");
    }
});
app.MapGet("/samples/higlabo-json", RazorRenderer.View("/Pages/Samples/JsonSample.cshtml"));
app.MapPageTodo();
app.MapViewTodo();
app.Run();
