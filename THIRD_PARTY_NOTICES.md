# Third-party source snapshots

## HigLabo

HigLabo.Web.UIの`HigLaboJson`、`HtmlElementQuery`、`ItemGroup`、`ClassInvoker`（TypeScript、生成済みJavaScript、source map）を、ローカルの`higlabo/Net9/HigLabo.Web.UI/StaticFiles`からコピーしています。

Source: https://github.com/higty/higlabo

`Reference`にはHigLaboAppで使用しているHigLabo DLLを同梱しています。取得元とファイルごとのハッシュは`Reference/SourceInfo.json`を参照してください。

Copyright © 2011- HigLabo. MIT License. 同リポジトリのライセンス本文は`LICENSES/HigLabo.txt`を参照してください。

## HTMX

`wwwroot/js/htmx-4.0.0.js`はHigLaboAppで使用中のHTMX 4.0.0のスナップショットです。HigLaboJsonが参照する内部APIを含む非圧縮版を使用しています。

Source: https://github.com/bigskysoftware/htmx

HTMX is distributed under the Zero-Clause BSD License. `LICENSES/htmx.txt`を参照してください。

## Original Todo sample

DbSharpApplication生成クラスの取得元：

https://github.com/higty/aspnet-htmx-todo-sample/tree/bcb5a09fc4b06498b5d3bb2c40cad32f5ce339e6/aspnet-htmx-todo-sample/Data/Generated/StoredProcedure

元の名前空間と生成コードを維持し、改行コードのみCRLFへ統一しています。

SourceInfoのCheckoutHeadはコピー時の作業ツリーのHEADであり、DLLのビルド元コミットを保証する値ではありません。同梱した実体はSHA-256で識別できます。
