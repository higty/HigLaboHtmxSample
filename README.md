# HigLabo HTMX Sample

English | [日本語](README.ja.md)

A Todo application built with .NET 10, ASP.NET Core, Razor, HTMX 4, SQL Server, and DbSharp.

The project follows the structure of [HigLaboApp](https://github.com/higty/HigLaboApp) and adapts the Todo application from [aspnet-htmx-todo-sample](https://github.com/higty/aspnet-htmx-todo-sample) into a single, small web project.

## Features

- List, add, edit, and delete Todos
- Switch between list and card views using ItemGroup tabs; the selected tab is preserved when filtering or reloading
- Server-side validation requiring a title of no more than 128 characters
- Priority (high, medium, or low) and an optional due date
- Filter by all Todos, Todos with a due date, or Todos without a due date
- Partial updates for lists and validation errors using HTML fragments rendered by Razor
- JSON requests using HigLaboJson and ASP.NET Core CSRF validation
- Selected-row highlighting with ItemGroup in the Todo views and demo table
- Method calls through ClassInvoker and a JSON preview for multiple rows, with no database required

This sample is intended for local learning and has no authentication. Before exposing it externally, configure authentication, authorization, HTTPS, and database connections for your environment.

## Requirements

- .NET SDK 10.0; if using Visual Studio, a version that supports .NET 10
- SQL Server and SQL Server Management Studio (SSMS)
- An up-to-date Chromium-based browser
- Node.js 20.19 or later and npm if modifying TypeScript or SCSS

HigLabo DLLs are included in `Reference`. The project does not reference local HigLaboApp or higlabo repositories. SQL Client, Newtonsoft.Json, and other packages are restored from NuGet.

## Getting started

### 1. Create the database

In SSMS, create a sample database named `aspnet_htmx_todo_sample`, select it, and run [Sql/Todo.sql](Sql/Todo.sql). If you already have the Todo table and five stored procedures from the original sample, you can reuse that database.

This SQL script is intended for a new database. It creates the `Todo` table and five stored procedures. Do not apply it unchanged to a database that already has a Todo table. The application does not create or modify the database or insert data at startup.

### 2. Configure the connection string

The application reads the same external JSON file as Program.cs in the original sample:

```text
C:\DevConfig\aspnet-htmx-todo-sample-config.json
```

Use the following format. This example connects to a local SQL Server using Windows authentication:

```json
{
  "ConnectionString": "Server=.;Database=aspnet_htmx_todo_sample;Trusted_Connection=Yes;Encrypt=True;TrustServerCertificate=True;Connection Timeout=120;"
}
```

If you already have this file for the original sample, you can share it between the applications. `TrustServerCertificate=True` is for local development. Adjust the server and database names for your environment. Keep this configuration file outside the repository, and do not commit actual connection strings to Git.

At startup, the application reads the JSON file and registers SampleSetting with dependency injection. Restart the application after changing the settings. Debug and Release use the same file. You do not need to configure the connection string in User Secrets or `appsettings.json`.

A missing configuration file or invalid JSON causes an error at startup. If the file exists but ConnectionString is empty, the application displays setup instructions.

### 3. Build and run

```powershell
dotnet restore .\HigLaboHtmxSample.sln
dotnet build .\HigLaboHtmxSample.sln --no-restore
dotnet run --project .\HigLaboHtmxSample.WebApp --launch-profile http
```

Open [http://localhost:5180](http://localhost:5180). In Visual Studio, open the solution, set WebApp as the startup project, and run it with the `http` profile.

If the configuration file exists with an empty connection string, the list layout and add page can still be displayed. Loading or saving Todos requires database setup; the application displays guidance when it is not configured. There is no in-memory data fallback.

## Project structure

```text
HigLaboHtmxSample.sln
HigLaboHtmxSample.WebApp/
  Core/                   Request bodies, Razor responses, and settings
  Data/                   TodoRecord and database retrieval
    Generated/            DbSharp-generated classes reused from the original sample
  Pages/Todo/             Pages and mutation APIs (_Api_Todo.cs)
  View/Todo/              HTML fragments, models, and component SCSS (_Api_View_Todo.cs)
  wwwroot/HigLabo/         Copies of HigLabo.Web.UI static files
  wwwroot/js/             HTMX and application TypeScript
  wwwroot/css/            Shared SCSS and generated CSS
Sql/Todo.sql              Database definitions to apply manually
Reference/                HigLabo DLLs matching HigLaboApp, with source and hash records
```

| URL | Purpose |
| --- | --- |
| `GET /`, `GET /todo` | Todo list page |
| `GET /samples/higlabo-json` | ItemGroup / ClassInvoker / HigLaboJson demo without a database |
| `GET /todo/add` | Add page |
| `GET /todo/{todoId}/edit` | Edit page |
| `POST /View/TodoListPanel` | List HTML matching the due-date filter |
| `POST /api/todo/add` | Add a Todo |
| `POST /api/todo/edit` | Edit a Todo |
| `POST /api/todo/delete` | Delete a Todo |

Pages handle initial rendering, `/View/...` returns partial HTML, and `/api/...` handles state changes. Add and Edit have separate parameter classes. Each retrieval method in `DB` returns results from one stored procedure call. For add and edit operations, the API sets values directly on the generated classes.

Forms are referenced through `parameter-panel`, and components through dedicated attributes. Validation errors replace the form HTML while retaining input values. Successful saves return to the list through `HX-Redirect`. The CSRF token is read from the page's meta tag and added to HTMX request headers.

## Modifying TypeScript / SCSS

Generated JavaScript and CSS are included, so npm is not required for a normal C# build or for running the application. After changing the sources, run the following commands from the repository root and commit the generated files as well:

```powershell
npm ci
npm run build
```

- Application JavaScript is generated from `wwwroot/js/App.ts`.
- Component SCSS lives beside its corresponding cshtml file and is imported by `wwwroot/css/site.scss`.
- `site.css` and `site.min.css` are generated with Sass. Do not edit them directly.
- `wwwroot/HigLabo` contains copied files. To change them, edit and compile the original sources in `Net9/HigLabo.Web.UI/StaticFiles` in the higlabo repository, then copy the output.
- Use CRLF line endings.

## Generated database code and dependencies

The DbSharp classes are reused from commit [`bcb5a09`](https://github.com/higty/aspnet-htmx-todo-sample/tree/bcb5a09fc4b06498b5d3bb2c40cad32f5ce339e6/aspnet-htmx-todo-sample/Data/Generated/StoredProcedure) of the original sample. Stored procedure names, parameters, and result columns are unchanged, so regeneration is unnecessary. The original namespace, `AspnetHtmxTodoSample.Data`, is also preserved.

If you change the schema, update the SQL and generate the corresponding classes with DbSharpApplication. Do not edit `Data/Generated` manually. Adding `SET NOCOUNT ON` to mutation stored procedures changes the affected-row count used to detect records that have already been deleted, so this sample's SQL does not use it.

Some dependencies of HigLabo.Web NuGet packages in the 10.x series are unpublished, so this project uses the same DLL reference approach as HigLaboApp. Required HigLabo DLLs are included in `Reference`; their sources, versions, and SHA-256 hashes are recorded in `Reference/SourceInfo.json`. When updating DLLs, use dependent HigLabo DLLs from the same build.

The application targets .NET 10. It includes an HTMX 4.0.0 snapshot from HigLaboApp and initializes the corresponding HigLaboJson integration. Sources are listed in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

## Verification status

- C# / Razor builds, Release publishing, and TypeScript / SCSS generation have been checked.
- Rendering of `GET /todo` and `GET /todo/add`, HTMX validation of empty and whitespace-only titles, and preservation of priority and due-date inputs have been checked.
- Rejection of 129-character titles, POST requests without a CSRF token, and HTTP 400 responses for invalid dates have been checked.
- Database setup guidance and prevention of saves when the database is unconfigured have been checked.
- Using the existing external JSON configuration, connection to local SQL Server, list retrieval, filtering by the presence or absence of a due date, and retrieval of an existing Todo's edit page have been checked with HTTP 200 responses.
- SQL has not been applied to the database, and data has not been changed through add, edit, or delete operations. Database persistence for saves and deletes remains unverified.

## ItemGroup / ClassInvoker / JSON demo for multiple rows

After starting the application, open “UIデモ” (UI demo) in the header or visit `/samples/higlabo-json`. Once the configuration file is in place, this page can be used before setting up the database.

1. Click a row's “選択” (Select) button or an input field. ItemGroup sets `current="true"` on that row, and SCSS highlights it in blue. The Select buttons also support keyboard operation.
2. Change the list name and each row's title, priority, and enabled checkbox, then click “JSONを生成” (Generate JSON). The page displays the formatted result of `HigLaboJson.Parse(panel, "this")`. All three rows are included in the Todos array, regardless of the selected row. Numeric inputs are represented as strings, and checkbox states as booleans.
3. “先頭行を選択” (Select first row) uses ClassInvoker to pass the group name and row identifier to ItemGroup.changeCurrentItem, selecting the first row.

The array's parent element has `name="Todos" hig-property-type="Array"`, and each row has `hig-property-type="Object"`. The name attributes of inputs inside each row become property names.

The following two examples use ClassInvoker. The SampleApp and ItemGroup instances are registered with `addClass` during initialization:

```html
<button type="button" class-invoker="click"
        class-invoker-args='{"ClassName":"SampleApp","FunctionName":"previewJson","Args":["[json-sample-panel]"]}'>
    JSONを生成
</button>
<button type="button" class-invoker="click"
        class-invoker-args='{"ClassName":"ItemGroup","FunctionName":"changeCurrentItem","Args":["JsonSampleRows","1"]}'>
    先頭行を選択
</button>
```

The implementation is in `Pages/Samples/JsonSample.cshtml` and `wwwroot/js/App.ts`. JSON is generated by the actual parser and displayed using textContent. Demo interactions do not send requests to the server or save data. The Todo forms use the same HigLaboJson integration to serialize HTMX requests as JSON.

Row selection, ClassInvoker calls, and inclusion of edited values and checkbox states in the JSON have been checked in a browser. Selection highlighting in both the database-backed Todo list and card views has also been checked.

## Switching Todo views

Open TODO from the header and use the “リスト” (List) and “カード” (Card) tabs to switch views. The tabs use `item-group="TodoViewMode"` with `item-group-id="List"` or `"Card"`.

As in HigLaboApp, the tabs and their content panels share the same `item-group` and `item-group-id`. Panels use the `item-group-current-only-visible` class, and visibility follows the `current="true"` attribute managed directly by ItemGroup.

The tabs sit outside the region updated by HTMX. After an HTML update, HigLabo.Web.UI's `HtmlElementQueryInvoke("[todo-view-tabs] [current='true']", "setCurrentItem")` applies the active tab to the new content panels. The existing ClassInvoker handles this response header, preserving the view mode after filtering by due date or reloading.

The list and cards are generated from the same database result, fetched once. Row and card selection also uses the same ItemGroup, keeping selections in sync when switching views. No new APIs or database objects have been added.

Using existing Todo data in a browser, switching between list and card views, preserving the active tab after filtering or reloading in card view, keeping selection in sync across both views, and highlighting the active header navigation item have been checked.
