# GSI API Client

国土地理院のAPIクライアント

- 経緯度 => ジオイド高
- 経緯度 => 市区町村コード, 地域名
- 出発地点の経緯度, 目標地点の経緯度 => 方位, 距離

## Dependency

- [UniTask](https://github.com/cysharp/unitask)
- [Newtonsoft.Json](https://github.com/JamesNK/Newtonsoft.Json) (`com.newtonsoft.json`)
- [NuGetForUnity](https://github.com/GlitchEnzo/NuGetForUnity) で導入する NuGet パッケージ
  - RestSharp 112.1.0 以上
  - Polly 8.4.1

## Getting started

 `PackageManager`の`Add package from git URL` へ以下を入力する｡
   `https://github.com/bigdra50/GsiApiClient.git?path=Assets/GsiApiClient`

## Development

`api/` 以下の OpenAPI 定義から C# クライアントと API ドキュメントを生成するツールは npm で管理しています｡
Node.js 22 以上が必要です｡クライアントの生成には Java も必要です｡

```sh
npm ci
npm run generate   # api/apigen_cs, api/elev_apigen_cs に C# クライアントを生成
npm run docs       # api/*-redoc.html を生成
```
