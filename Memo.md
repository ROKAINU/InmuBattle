#### Memo

### セットアップ
・check-meta-files.ymlの全ての"Template/Assets"を"現在のプロジェクト名/Assets"に変更する
・GameMainScene内のTestObjectsのTriInspectorのテストコンポーネントを操作し、正しく動作する確認する

## Git LFS を必ず使用する
理由：FontのAssetが100MBを超えるため

# コマンド
git lfs install
git lfs track

### 新規実装を行う際
Unity実機で動作させる必要がある際、実装の後にTemplateディレクトリ中に於いて、Assets・Packages・ProjectSettings以外を削除する

### 重要コメント群
・未実装　 ： 必要な実装ができていないものに対してコメントを付ける
・未確認　 ： 正しく動作するか確認できていないものに対してコメントを付ける
・不安要素 ： 問題点がありそうで後程に修正の判断を行う部分に対してコメントを付ける

### コーディング規約について
このテンプレートは自動的に以下を適用します。
自動適用される設定

エディタ設定（.editorconfig）
コードスニペット（state, usecase, iservice）

### スニペット使用方法
入力生成されるものstate + TabState パターンのクラスusecase + TabUseCase パターンのクラスiservice + TabService インターフェース

###  コード自動修正（オプション）
bash# フォーマットをまとめて修正したい場合
dotnet format

将来、チーム開発に移行するとき
以下を必要に応じて追加してください。

Roslyn Analyzer（コード品質チェック）
pre-commit hook（commit前の自動チェック）
GitHub Actions（CI/CDでの自動検証）

個人開発の段階ではこれらは不要です。