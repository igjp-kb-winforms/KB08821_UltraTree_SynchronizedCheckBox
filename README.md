# UltraTree – ツリー ノードのチェックボックスの同期化

UltraTree のノードのチェックボックスを、親子で同期させるサンプルです。
`UltraTree.Override.NodeStyle` に `NodeStyle.SynchronizedCheckBox` を指定するだけで、同期機能が有効になります。

詳しい解説は、KB 記事「[UltraTree – ツリー ノードのチェックボックスの同期化](https://kb.jp.infragistics.com/?p=8821)」を参照してください。

## ポイント

- [Form1.cs](UltraTree_Checkbox_Sync/Form1.cs): コンストラクターでノードを追加したあと、`ultraTree1.Override.NodeStyle = NodeStyle.SynchronizedCheckBox` を設定しています。

## 実行方法

Visual Studio でソリューション `UltraTree_Checkbox_Sync.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.7.2 で、Infragistics Windows Forms の 22.1 (`Infragistics4.*.v22.1`) を参照します。
このサンプルは、作成時点の版のまま保存しています。Infragistics 製品のライセンスと、該当バージョンのアセンブリが必要です。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
