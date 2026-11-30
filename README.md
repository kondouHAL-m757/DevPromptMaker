# 開発お題メーカー

開発練習用のお題をランダムに生成する、C# / WPF の Windows デスクトップアプリです。

## 実行

Windows と .NET 10 SDK が必要です。

```powershell
dotnet run --project DevPromptMaker.csproj
```

アプリを起動するとお題がひとつ表示されます。画面下部でプログラミング言語とデータベースを「ランダム」または個別指定に切り替えてから、「新しいお題をつくる」で再生成できます。データベースは「使用しない」ことも指定できます。「お題をコピー」で表示中のお題全体をクリップボードにコピーできます。生成内容は保存されません。

## ビルド

```powershell
dotnet build DevPromptMaker.csproj
```
