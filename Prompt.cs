namespace DevPromptMaker;

public sealed record Prompt(
    string AppName,
    string Language,
    IReadOnlyList<string> Features,
    string Database)
{
    public bool UsesDatabase => Database != "使用しない";

    public string ToJapaneseText() =>
        $"【開発お題】{AppName}\n" +
        $"プログラミング言語：{Language}\n" +
        $"データベース：{(UsesDatabase ? $"使用する（{Database}）" : "使用しない")}\n" +
        "機能案：\n" +
        string.Join("\n", Features.Select((feature, index) => $"  {index + 1}. {feature}"));
}
