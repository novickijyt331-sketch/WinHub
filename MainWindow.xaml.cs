using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace WinHub;

public partial class MainWindow : Window
{
    // Добавляйте сюда свои программы: "Название" -> "путь к exe или команда"
    private static readonly Dictionary<string, string> Programs = new()
    {
        ["Блокнот"] = "notepad.exe",
        ["Калькулятор"] = "calc.exe",
    };

    public MainWindow()
    {
        InitializeComponent();

        DarkSwitch.IsChecked = WindowsSettings.GetDarkMode();
        AnimSwitch.IsChecked = WindowsSettings.GetAnimations();

        foreach (var (name, path) in Programs)
        {
            var button = new Button { Content = name, Tag = path };
            button.Click += RunProgram_Click;
            ProgramsList.Children.Add(button);
        }
    }

    private void ShowPanel(UIElement panel)
    {
        BackgroundPanel.Visibility = Visibility.Collapsed;
        SettingsPanel.Visibility = Visibility.Collapsed;
        ProgramsPanel.Visibility = Visibility.Collapsed;
        panel.Visibility = Visibility.Visible;
    }

    private void ShowBackground_Click(object sender, RoutedEventArgs e) => ShowPanel(BackgroundPanel);
    private void ShowSettings_Click(object sender, RoutedEventArgs e) => ShowPanel(SettingsPanel);
    private void ShowPrograms_Click(object sender, RoutedEventArgs e) => ShowPanel(ProgramsPanel);

    private void DarkSwitch_Click(object sender, RoutedEventArgs e) =>
        WindowsSettings.SetDarkMode(DarkSwitch.IsChecked == true);

    private void AnimSwitch_Click(object sender, RoutedEventArgs e) =>
        WindowsSettings.SetAnimations(AnimSwitch.IsChecked == true);

    private void RunProgram_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string path }) return;
        try
        {
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось запустить: {ex.Message}", "WinHub");
        }
    }
}
