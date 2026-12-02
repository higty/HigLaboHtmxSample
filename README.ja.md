# HigLabo HTMX Sample

[English](README.md) | 日本語

.NET 10 / ASP.NET Core / Razor / HTMX 4 / SQL Server / DbSharpによるTodoアプリです。

コードの構成は[HigLaboApp](https://github.com/higty/HigLaboApp)を参考にし、[aspnet-htmx-todo-sample](https://github.com/higty/aspnet-htmx-todo-sample)のTodoを小さな1つのWebプロジェクトにまとめています。

## 機能

- Todoの一覧・追加・編集・削除
- ItemGroupのタブでリスト表示・カード表示を切り替え（選択タブは絞り込み・再読み込み時にも維持）
- タイトルの必須・128文字以内のサーバー検証
- 優先度（高・中・低）と任意の期限
- 「すべて・期限あり・期限なし」の一覧絞り込み
- Razorで生成したHTML断片による一覧と入力エラーの部分更新
- HigLaboJsonによるJSON送信とASP.NET CoreのCSRF検証
- ItemGroupによるTodo一覧とデモテーブルの選択行ハイライト
- ClassInvokerからのメソッド呼び出しと、複数行JSONのプレビュー（DB不要）

認証を持たないローカル学習用サンプルです。外部公開する場合は認証・認可、HTTPS、接続先などを利用環境に合わせて設定してください。

## 必要なもの

- .NET SDK 10.0（Visual Studioで開く場合は.NET 10対応版）
- SQL ServerとSQL Server Management Studio（SSMS）
- Chromium系の最新ブラウザー
- TypeScript / SCSSを変更する場合はNode.js 20.19以降とnpm

HigLaboのDLLは`Reference`に同梱しています。ローカルのHigLaboAppやhiglaboリポジトリへの参照はありません。SQL Client、Newtonsoft.JsonなどはNuGetから復元します。

## 起動

### 1. データベースの作成

SSMSでサンプル用データベース`aspnet_htmx_todo_sample`を作成し、そのデータベースを選択して[Sql/Todo.sql](Sql/Todo.sql)を実行してください。旧サンプルで作成済みのTodoテーブルと5つのストアドがあれば、そのDBをそのまま使用できます。

このSQLは新規データベース用です。`Todo`テーブルと5つのストアドを作成します。既存のTodoテーブルがあるデータベースにはそのまま適用しないでください。アプリ起動時にDBの作成・変更・データ投入は行いません。

### 2. 接続文字列の設定

旧サンプルのProgram.csと同じ外部JSONファイルを読み込みます。

```text
C:\DevConfig\aspnet-htmx-todo-sample-config.json
```

ファイルの内容は次の形式です。ローカルSQL Server / Windows認証の例です。

```json
{
  "ConnectionString": "Server=.;Database=aspnet_htmx_todo_sample;Trusted_Connection=Yes;Encrypt=True;TrustServerCertificate=True;Connection Timeout=120;"
}
```

旧サンプル用のファイルが既にある場合は、そのファイルを共用できます。`TrustServerCertificate=True`はローカル開発用です。サーバー名とDB名は利用環境に合わせて変更してください。この設定ファイルはリポジトリの外に置き、実際の接続文字列をGitへ登録しないでください。

起動時にJSONを読み込み、SampleSettingをDIへ登録します。設定の変更後はアプリを再起動してください。Debug / Releaseで同じファイルを使用します。接続文字列をUser Secretsや`appsettings.json`に設定する必要はありません。

設定ファイルが存在しない場合やJSONが不正な場合は起動時にエラーになります。ファイルが存在し、ConnectionStringが空の場合は、画面に設定案内を表示します。

### 3. ビルドと実行

```powershell
dotnet restore .\HigLaboHtmxSample.sln
dotnet build .\HigLaboHtmxSample.sln --no-restore
dotnet run --project .\HigLaboHtmxSample.WebApp --launch-profile http
```

[http://localhost:5180](http://localhost:5180)を開いてください。Visual Studioではソリューションを開き、WebAppをスタートアッププロジェクトにして`http`プロファイルで起動できます。

設定ファイルが存在し、接続文字列が空の場合でも一覧の枠と追加画面は表示できます。一覧の取得や保存にはDBのセットアップが必要で、未設定時は案内を表示します。代替のメモリデータは使用しません。

## コードの構成

```text
HigLaboHtmxSample.sln
HigLaboHtmxSample.WebApp/
  Core/                   リクエスト本文・Razor応答・設定
  Data/                   TodoRecordとDB取得処理
    Generated/            既存サンプルから再利用したDbSharp生成クラス
  Pages/Todo/             ページと更新API（_Api_Todo.cs）
  View/Todo/              HTML断片・モデル・部品SCSS（_Api_View_Todo.cs）
  wwwroot/HigLabo/         HigLabo.Web.UIの静的ファイルのコピー
  wwwroot/js/             HTMX本体とアプリのTypeScript
  wwwroot/css/            共通SCSSと生成済みCSS
Sql/Todo.sql              手動適用するDB定義
Reference/                HigLaboAppと同じHigLabo DLLと取得元・ハッシュの記録
```

| URL | 役割 |
| --- | --- |
| `GET /`、`GET /todo` | Todo一覧のページ |
| `GET /samples/higlabo-json` | DB不要のItemGroup / ClassInvoker / HigLaboJsonデモ |
| `GET /todo/add` | 追加ページ |
| `GET /todo/{todoId}/edit` | 編集ページ |
| `POST /View/TodoListPanel` | 期限条件に一致する一覧のHTML |
| `POST /api/todo/add` | 追加 |
| `POST /api/todo/edit` | 編集 |
| `POST /api/todo/delete` | 削除 |

画面の初回表示はページ、部分表示は`/View/...`、状態変更は`/api/...`に分けています。Add/Editのパラメータクラスも分離しています。取得用の`DB`メソッドは1回のストアド呼び出しで結果を返し、追加・編集はAPIから生成クラスへ直接値を設定します。

フォームは`parameter-panel`、部品は専用属性で参照します。入力エラー時はフォームのHTMLを置換して入力値を維持し、保存成功時は`HX-Redirect`で一覧へ移動します。CSRFトークンはページのmetaタグからHTMXのリクエストヘッダーへ設定します。

## TypeScript / SCSSの変更

JavaScriptとCSSの生成済みファイルを含むため、C#の通常ビルドと起動にnpmは不要です。ソースを変更した場合は、ルートで以下を実行し、生成物も一緒にコミットします。

```powershell
npm ci
npm run build
```

- アプリのJavaScriptは`wwwroot/js/App.ts`から生成します。
- 部品SCSSは対応するcshtmlの隣に置き、`wwwroot/css/site.scss`から読み込みます。
- `site.css`と`site.min.css`はSassで生成し、直接編集しません。
- `wwwroot/HigLabo`はコピー先です。変更する場合はhiglaboの`Net9/HigLabo.Web.UI/StaticFiles`を正本として修正・コンパイルしてからコピーしてください。
- 改行コードはCRLFです。

## DB生成コードと参照元

DbSharpクラスは、旧サンプルのコミット[`bcb5a09`](https://github.com/higty/aspnet-htmx-todo-sample/tree/bcb5a09fc4b06498b5d3bb2c40cad32f5ce339e6/aspnet-htmx-todo-sample/Data/Generated/StoredProcedure)の生成物を再利用しています。ストアド名・引数・結果列を維持しているため再生成は不要です。生成コードの元の名前空間`AspnetHtmxTodoSample.Data`も維持しています。

スキーマを変更する場合はSQLを修正した後、DbSharpApplicationで対応クラスを生成してください。`Data/Generated`は手動編集しません。`SET NOCOUNT ON`を更新ストアドに追加すると影響件数による削除済み判定が変わるため、このサンプルのSQLでは使用していません。

HigLabo.WebのNuGet 10系には未公開の依存パッケージがあるため、HigLaboAppと同じDLL参照方式を採用しています。必要なHigLabo DLLを`Reference`に同梱し、取得元・バージョン・SHA-256を`Reference/SourceInfo.json`に記録しています。DLLを更新する場合は依存するHigLabo DLLも同じビルドのものに揃えてください。

アプリのターゲットは.NET 10です。HTMX 4.0.0はHigLaboAppのスナップショットを同梱し、それに対応したHigLaboJsonを初期化します。取得元は[THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)に記載しています。

## 確認状況

- C# / RazorのビルドとRelease発行、TypeScript / SCSSの生成を確認しました。
- `GET /todo`と`GET /todo/add`の画面表示、空タイトル・空白タイトルのHTMX入力検証と優先度・期限の保持を確認しました。
- 129文字のタイトル拒否、CSRFトークンなしのPOSTと不正な日付の400応答を確認しました。
- DBのセットアップ案内と、DB未設定時に保存されないことを確認しました。
- 既存の外部JSON設定を使い、ローカルSQL Serverへの接続、一覧取得、期限あり・なしの絞り込み、既存Todoの編集画面取得をHTTP 200で確認しました。
- DBへのSQL適用と、追加・編集・削除によるデータ変更は行っていません。保存・削除のDB反映は未確認です。


## ItemGroup / ClassInvoker / 複数行JSONのデモ

起動後、ヘッダーの「UIデモ」または `/samples/higlabo-json` を開いてください。このページは設定ファイルを用意すれば、DBのセットアップ前でも操作できます。

1. 行の「選択」ボタンや入力欄をクリックすると、ItemGroupが該当する行に`current="true"`を設定し、SCSSで青くハイライトします。キーボードでも「選択」ボタンを操作できます。
2. 一覧名・各行のタイトル・優先度・有効チェックを変更し、「JSONを生成」を押します。`HigLaboJson.Parse(panel, "this")`の実行結果を整形して表示します。全3行がTodos配列に入り、選択行に限定されません。数値入力も文字列で、チェック状態はbooleanで表現されます。
3. 「先頭行を選択」はClassInvokerからItemGroup.changeCurrentItemへグループ名と行番号を渡し、1行目を選択します。

配列の親要素には`name="Todos" hig-property-type="Array"`、各行には`hig-property-type="Object"`を付けます。行内のinputのname属性がプロパティ名になります。

ClassInvokerの使用例は次の2つです。初期化時にSampleAppとItemGroupのインスタンスを`addClass`で登録しています。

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

実装は`Pages/Samples/JsonSample.cshtml`と`wwwroot/js/App.ts`です。JSONは実際のパーサーで生成し、textContentで表示しています。このデモの操作はサーバーへ送信せず、保存もしません。既存のTodoフォームでは同じHigLaboJsonを使ってHTMXリクエストをJSON化しています。

デモページはブラウザーで行選択、ClassInvoker呼び出し、編集値・チェック状態のJSON反映を確認しています。DBを使うTodo一覧でも、リストとカードの選択ハイライトを確認しました。


## Todo一覧の表示切り替え

ヘッダーのTODOから一覧を開き、「リスト」「カード」のタブで表示形式を切り替えます。タブには`item-group="TodoViewMode"`と`item-group-id="List"`または`"Card"`を指定しています。

HigLaboAppと同じく、タブと表示パネルに同じ`item-group`・`item-group-id`を付けます。パネルには`item-group-current-only-visible`クラスを指定し、ItemGroupが直接付け替える`current="true"`で表示を切り替えます。

タブはHTMX更新領域の外に置いています。HTML更新後は、HigLabo.Web.UIの`HtmlElementQueryInvoke("[todo-view-tabs] [current='true']", "setCurrentItem")`で現在のタブを新しい表示パネルにも反映します。この応答ヘッダーを既存のClassInvokerが処理し、期限絞り込み・再読み込み後も表示形式を維持します。

リストとカードは同じ1回のDB取得結果から生成します。行・カードの選択も同じItemGroupを使用し、表示形式を切り替えても選択状態が対応します。新しいAPIやDBオブジェクトは追加していません。

ブラウザーで既存Todoデータを使い、リストとカードの相互切り替え、カード表示中の期限絞り込み・再読み込み後のタブ維持、両ビュー間の選択状態の対応、ヘッダーの現在地表示を確認しています。
