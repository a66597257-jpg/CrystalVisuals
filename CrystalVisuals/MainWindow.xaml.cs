using Microsoft.Win32;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace CrystalVisuals;

public partial class MainWindow : Window
{
    private string _currentFolder = "";
    private string _currentKind = "";
    private readonly string _gameRoot = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".crystalvisuals");

    public MainWindow()
    {
        InitializeComponent();
        Directory.CreateDirectory(_gameRoot);
        ShowHome();
    }

    private void ShowHome()
    {
        _currentKind = "";
        ManagerButtons.Visibility = Visibility.Collapsed;
        SectionTitle.Text = "Добро пожаловать!";
        SectionDescription.Text = "Выбери раздел слева. Менеджеры файлов могут добавлять локальные файлы и открывать игровые папки.";
        ItemsList.Items.Clear();
    }

    private void ShowManager(string kind, string folderName, string description)
    {
        _currentKind = kind;
        _currentFolder = Path.Combine(_gameRoot, folderName);
        Directory.CreateDirectory(_currentFolder);
        ManagerButtons.Visibility = Visibility.Visible;
        SectionTitle.Text = kind;
        SectionDescription.Text = description + "\nПапка: " + _currentFolder;
        RefreshItems();
    }

    private void RefreshItems()
    {
        if (string.IsNullOrEmpty(_currentFolder)) return;
        ItemsList.Items.Clear();
        var files = Directory.GetFiles(_currentFolder);
        foreach (var file in files) ItemsList.Items.Add(Path.GetFileName(file));
        if (files.Length == 0) ItemsList.Items.Add("Папка пока пустая — добавь совместимый файл.");
    }

    private void Home_Click(object sender, RoutedEventArgs e) => ShowHome();
    private void Versions_Click(object sender, RoutedEventArgs e)
    {
        ShowHome();
        SectionTitle.Text = "Версии Minecraft";
        SectionDescription.Text = "В интерфейсе доступны 1.16.5, 1.21 и 1.21.4. Автоматическая загрузка игровых файлов будет добавлена отдельно.";
        foreach (var v in new[] { "Minecraft 1.16.5", "Minecraft 1.21", "Minecraft 1.21.4" }) ItemsList.Items.Add(v);
    }
    private void Mods_Click(object sender, RoutedEventArgs e) =>
        ShowManager("Mods", "mods", "Добавляй сюда совместимые .jar моды. Для работы нужны соответствующие загрузчик и версия игры.");
    private void Shaders_Click(object sender, RoutedEventArgs e) =>
        ShowManager("Shaders", "shaderpacks", "Добавляй сюда архивы шейдеров (.zip). Для их использования потребуется совместимый Iris или OptiFine.");
    private void Packs_Click(object sender, RoutedEventArgs e) =>
        ShowManager("Resource Packs", "resourcepacks", "Добавляй сюда ресурс-паки (.zip).");
    private void Builds_Click(object sender, RoutedEventArgs e)
    {
        ShowHome();
        SectionTitle.Text = "Сборки";
        SectionDescription.Text = "Раздел готовится: здесь появится установка готовых наборов модов.";
    }
    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        ShowHome();
        SectionTitle.Text = "Настройки";
        SectionDescription.Text = $"Папка данных лаунчера: {_gameRoot}\nНастройки Java и RAM появятся после подключения полноценного игрового запуска.";
    }

    private void AddFile_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(_currentKind)) return;
        var dialog = new OpenFileDialog
        {
            Title = "Выбери файл для " + _currentKind,
            Filter = _currentKind == "Mods" ? "Файлы модов (*.jar)|*.jar|Все файлы (*.*)|*.*"
                : "Архивы (*.zip)|*.zip|Все файлы (*.*)|*.*",
            Multiselect = true
        };
        if (dialog.ShowDialog() != true) return;
        foreach (var source in dialog.FileNames)
        {
            var destination = Path.Combine(_currentFolder, Path.GetFileName(source));
            if (File.Exists(destination))
            {
                MessageBox.Show($"Файл уже существует: {Path.GetFileName(source)}", "Crystal Visuals");
                continue;
            }
            File.Copy(source, destination);
        }
        RefreshItems();
    }

    private void Refresh_Click(object sender, RoutedEventArgs e) => RefreshItems();

    private void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(_currentFolder))
            Process.Start(new ProcessStartInfo("explorer.exe", _currentFolder) { UseShellExecute = true });
    }

    private void Install_Click(object sender, RoutedEventArgs e)
    {
        var selected = (VersionBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "не выбрана";
        MessageBox.Show($"Выбрана Minecraft {selected}. Онлайн-установщик ещё не подключён.", "Crystal Visuals");
    }

    private void Launch_Click(object sender, RoutedEventArgs e) =>
        MessageBox.Show("Запуск игры ещё не подключён. Нужны установка игровых файлов и официальная авторизация Microsoft.", "Crystal Visuals");

    private void AddAccount_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AccountDialog { Owner = this };
        if (dialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(dialog.PlayerName))
        {
            AccountName.Text = dialog.PlayerName.Trim();
            AccountStatus.Text = "Локальный профиль. Это не Microsoft-аккаунт и не подтверждает владение Minecraft.";
            File.WriteAllText(Path.Combine(_gameRoot, "profile.txt"), dialog.PlayerName.Trim());
        }
    }
}