# Changelog

## [Unreleased]

### Security
- RestSharp を 111.4.1 から 112.1.0 に更新 (ヘッダーの CRLF インジェクション対策)
- System.Text.Json を 8.0.4 から 8.0.6 に更新
- RestSharp の nuspec に書かれた System.Text.Json の最低バージョンを 8.0.6 に修正 (Dependabot の CVE-2024-43485 警告への対応)
- 開発用の npm パッケージを更新し､ `npm audit` の指摘を 0 件に

### Changes
- 非推奨の `redoc-cli` を削除し､ `@redocly/cli` でドキュメントを生成するよう変更
- npm にクライアント生成とドキュメント生成のスクリプトを追加
- `RequestLonLat2AddressAsync` に `CancellationToken` を渡せるように
- 住所取得で `HttpClient` を使い回し､ 緯度経度をカルチャに依存しない書式で送るよう修正
- `RequestBase` で `UnityWebRequest` を破棄し､ 上限 0 のときに待ち続ける問題を修正

## [0.0.1] - 2022-06-03

### Changes
- test upm