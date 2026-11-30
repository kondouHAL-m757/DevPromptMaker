namespace DevPromptMaker;

public sealed class PromptGenerator
{
    public const string RandomOption = "ランダム";
    public const string NoDatabaseOption = "使用しない";

    private static readonly string[] AppNames =
    [
        "まち歩き発見ノート", "今日の献立パレット", "読書ログの小箱", "旅じたくチェック",
        "植物みまもり日記", "習慣のしおり", "映画メモ帳", "カフェめぐりマップ",
        "おうち在庫リスト", "学びの積み木", "ひらめきストック", "家計の見える化ノート"
    ];

    public static IReadOnlyList<string> Languages { get; } = Array.AsReadOnly(new[]
    {
        "C", "C#", "C++", "Java", "Kotlin", "Swift", "Go", "Rust", "Python",
        "JavaScript", "TypeScript", "PHP", "Ruby", "Dart", "Visual Basic .NET",
        "PowerShell", "R"
    });

    private static readonly string[] FeatureIdeas =
    [
        "キーワードやカテゴリで絞り込める", "お気に入りを登録して一覧で見られる",
        "入力内容を編集・削除できる", "日付ごとの記録をカレンダーで確認できる",
        "条件に合わせておすすめを表示する", "一覧を名前や日付で並べ替えられる",
        "入力漏れをわかりやすく知らせる", "達成状況をグラフで振り返られる",
        "画面の色や表示密度を切り替えられる", "検索結果をファイルに書き出せる",
        "サンプルデータを追加・リセットできる", "複数の項目をまとめて管理できる",
        "入力内容を確認してから登録できる", "今日のおすすめをランダムに提案する"
    ];

    public static IReadOnlyList<string> Databases { get; } = Array.AsReadOnly(new[]
    {
        "SQLite", "SQL Server", "PostgreSQL", "MySQL", "MariaDB", "Oracle Database",
        "MongoDB", "Redis"
    });

    private Prompt? _previous;

    public Prompt Generate(string? language = null, string? database = null)
    {
        Prompt next;
        do
        {
            var features = PickFeatures(3);
            var selectedDatabase = database ?? (Random.Shared.Next(2) == 0
                ? NoDatabaseOption
                : Pick(Databases));

            next = new Prompt(
                Pick(AppNames),
                language ?? Pick(Languages),
                features,
                selectedDatabase);
        }
        while (_previous is not null && SamePrompt(next, _previous));

        _previous = next;
        return next;
    }

    private static string Pick(IReadOnlyList<string> options) =>
        options[Random.Shared.Next(options.Count)];

    private static string[] PickFeatures(int count)
    {
        var shuffled = (string[])FeatureIdeas.Clone();
        for (var index = 0; index < count; index++)
        {
            var selectedIndex = Random.Shared.Next(index, shuffled.Length);
            (shuffled[index], shuffled[selectedIndex]) = (shuffled[selectedIndex], shuffled[index]);
        }

        return shuffled[..count];
    }

    private static bool SamePrompt(Prompt left, Prompt right) =>
        left.AppName == right.AppName &&
        left.Language == right.Language &&
        left.Database == right.Database &&
        left.Features.SequenceEqual(right.Features);
}
