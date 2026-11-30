# GameEngine

ATMERA を描画基盤として利用するモジュール型ゲームエンジン SDK「Aeris Engine」です。

## 開発目標

- 描画ライブラリとゲームエンジンの責務分離
- シーンおよびゲームオブジェクト管理
- 入力、物理、オーディオなどのゲーム制作機能
- アセット管理
- 拡張可能なモジュール機構
- プロジェクト単位のモジュール管理とバージョン固定

## 依存関係

| Path | Repository |
| --- | --- |
| External/RenderingLibrary | RenderingLibrary |

`External/RenderingLibrary` は [ATMERA 基本 SDK v0.1.4 Preview](https://github.com/FUREQ-DEVELOP/RenderingLibrary/releases/tag/v0.1.4) の配布先を参照します。[Bloom](https://github.com/FUREQ-DEVELOP/RenderingLibrary/releases/tag/component-bloom-v0.1.0) や [Module Framework](https://github.com/FUREQ-DEVELOP/RenderingLibrary/releases/tag/component-module-framework-v0.1.0) は必要なプロジェクトで別途取得します。ATMERA を利用したゲームでは、GameEngine のクレジットに加えて ATMERA の [ライセンス](External/RenderingLibrary/LICENSE) に定めるクレジットも必要です。

## 関連製品

- EngineEditor
- EngineHub

## 統合開発環境

EngineWorkspace（Organization内部）

## 管理担当

Engine-Team

## 開発状況

最初の実装として `src/Aeris.Engine` に描画 API に依存しないシーン、キューブの配置、シーン JSON 保存・読み込みを追加しました。描画 API と描画プラグインは ATMERA 側が所有し、Aeris のパッケージは ATMERA に依存できます。逆方向の依存は禁止します。`dotnet run --project Tests/Aeris.Engine.Tests/Aeris.Engine.Tests.csproj -c Release` でシーンの検証を実行できます。

## ライセンス

[GameEngine Proprietary Use License 1.0](LICENSE) を適用します。クレジット表記付きで、未改変の GameEngine を使った完成済みゲームと必要な実行コンポーネントを一体として配布できます。エンジン SDK 本体の改変・単体再配布には FUREQ-DEVELOP の事前の明示的な書面許可が必要です。描画ライブラリなどの依存物には、それぞれのライセンスが適用されます。

必須クレジット: `GameEngine (c) 2026 FUREQ-DEVELOP. Used under license.`

## 利用方法

- 作業は `main` からブランチを作成し、Pull Requestで提案してください。
- タスクはGitHub Issues / Projectsで管理します。
- 変更の責務: GameEngine。担当Team: `Engine-Team`。
- 依存関係や開発状況は [DevelopmentDocs](https://github.com/FUREQ-DEVELOP/DevelopmentDocs) を参照してください。
