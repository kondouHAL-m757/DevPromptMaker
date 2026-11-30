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

## Pull Request と GitHub Copilot code review

### GitHub リポジトリへの接続（新規リポジトリの場合）

GitHub 上に空のリポジトリを作成し、次のコマンドで接続先を設定します。`<OWNER>` と `<REPOSITORY>` は実際の値に置き換えてください。2つ目のコマンドで、現在のコミットをGitHubの `main` ブランチとして登録します。

```powershell
git remote add origin https://github.com/<OWNER>/<REPOSITORY>.git
git push origin HEAD:main
```

GitHub の認証を求められた場合は、組織で許可された認証方法を使用してください。既存のGitHubリポジトリを使う場合は、既存の `origin` やブランチを確認し、次の手順ではそのリポジトリの既定ブランチから作業ブランチを作成してください。

### 変更をPRにする

1. 作業用ブランチを作成します。

   ```powershell
   git switch -c feature/変更内容
   ```

2. 変更を実装し、ビルドで確認します。

   ```powershell
   dotnet build DevPromptMaker.csproj --configuration Release
   ```

3. 変更をコミットしてGitHubへ送信します。

   ```powershell
   git add .
   git commit -m "変更内容を簡潔に記述"
   git push -u origin feature/変更内容
   ```

4. GitHub のリポジトリで **Compare & pull request** を選び、変更先ブランチ（通常は `main`）を確認してPRを作成します。
5. 作成したPRの **Conversation** ページを開き、右側の **Reviewers** 欄で **Copilot** が選択されていることを確認します。表示されていない場合は、Reviewersの編集・管理から追加できるか確認し、それでも選べない場合は下記の利用設定を確認してください。
6. **Request** を押す前にレビューの詳しさを選べる場合は設定し、Copilotの横にある **Request** をクリックします。**Lite** は軽め、**Balanced** は標準、**Max** はより徹底したレビュー（AIクレジット消費が大きくなる場合あり）です。**Adaptive** が表示される場合は、変更内容に応じてCopilotが詳しさを選びます。選択肢は利用環境によって異なります。
7. レビュー完了後、PRの概要コメントと変更行に付いたコメントを読みます。コメントの **High** / **Medium** / **Low** などの重要度を参考にしつつ、該当コードを確認して対応を判断します。通常のCopilotレビューは **Comment** であり、必須の人間の承認の代わりにはなりません。**Checks** タブまたは **Actions** でビルド結果も確認します。
8. 修正が必要な場合は、同じ作業ブランチで修正・ビルド確認・コミットを行い、pushします。pushだけでは通常再レビューは自動で始まりません。再レビューする場合は、PR右側の **Reviewers** 欄でCopilotの横にある再依頼アイコン（**Re-request review from Copilot**）を選び、届いた新しいコメントを確認します。対応が済んだ会話は内容を確認してから **Resolve conversation** で解決します。
9. 指摘への対応と必要な人間のレビューが済んだら、リポジトリのルールに従ってマージします。

### Copilotレビューの前提

- リポジトリまたは所属組織で GitHub Copilot code review が有効になっている必要があります。利用可否は契約プランや管理者のポリシーにも依存します。
- Copilotのレビューは通常、レビューコメントとして投稿され、必須承認の代わりにはなりません。指摘を確認し、人間によるレビューも行ってください。
- このリポジトリのCopilotレビューでは [`.github/copilot-instructions.md`](.github/copilot-instructions.md) の指示を参照します。
- PRを作成すると GitHub Actions が Windows 上で .NET 10 のReleaseビルドを実行します。失敗した場合はログを確認して修正してください。

Copilotの利用設定や最新の操作方法は、[GitHub公式のCopilot code review手順](https://docs.github.com/en/copilot/how-tos/use-copilot-agents/request-a-code-review/use-code-review)を参照してください。
