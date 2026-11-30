using System.Windows;

namespace DevPromptMaker;

public partial class MainWindow : Window
{
    private readonly PromptGenerator _generator = new();
    private Prompt? _currentPrompt;

    public MainWindow()
    {
        InitializeComponent();
        GeneratePrompt();
    }

    private void GenerateButton_Click(object sender, RoutedEventArgs e) => GeneratePrompt();

    private void CopyButton_Click(object sender, RoutedEventArgs e)
    {
        if (_currentPrompt is null)
        {
            StatusText.Text = "先にお題を生成してください。";
            return;
        }

        try
        {
            Clipboard.SetText(_currentPrompt.ToJapaneseText());
            StatusText.Text = "お題をクリップボードにコピーしました。";
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            StatusText.Text = "コピーできませんでした。もう一度お試しください。";
        }
    }

    private void GeneratePrompt()
    {
        _currentPrompt = _generator.Generate();
        AppNameText.Text = _currentPrompt.AppName;
        LanguageText.Text = _currentPrompt.Language;
        DatabaseText.Text = _currentPrompt.UsesDatabase
            ? $"使用する · {_currentPrompt.Database}"
            : "使用しない";
        FeaturesList.ItemsSource = _currentPrompt.Features;
        StatusText.Text = "お題は保存されません。";
    }
}
