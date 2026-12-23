using Microsoft.Win32;
using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MyDesktopStudio;

public partial class MainWindow : Window
{
    private string? _selectedWallpaper;

    private const uint SPI_SETDESKWALLPAPER = 0x0014;
    private const uint SPIF_UPDATEINIFILE = 0x01;
    private const uint SPIF_SENDCHANGE = 0x02;

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool SystemParametersInfo(
        uint uiAction, uint uiParam, string pvParam, uint fWinIni);

    public MainWindow()
    {
        InitializeComponent();
    }

    private void ChooseWallpaper_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Выбери изображение для рабочего стола",
            Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp;*.tif;*.tiff",
            CheckFileExists = true
        };

        if (dialog.ShowDialog() != true)
            return;

        try
        {
            _selectedWallpaper = dialog.FileName;
            WallpaperPreview.Source = new BitmapImage(new Uri(_selectedWallpaper));
            PreviewHint.Visibility = Visibility.Collapsed;
            SelectedFileText.Text = System.IO.Path.GetFileName(_selectedWallpaper);
            StatusText.Text = "Обои выбраны. Нажми «Установить на рабочий стол» в следующем обновлении.";
            ApplyWallpaper();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось открыть изображение:\n{ex.Message}",
                "MyDesktop Studio", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ApplyWallpaper()
    {
        if (string.IsNullOrWhiteSpace(_selectedWallpaper))
            return;

        bool result = SystemParametersInfo(
            SPI_SETDESKWALLPAPER, 0, _selectedWallpaper,
            SPIF_UPDATEINIFILE | SPIF_SENDCHANGE);

        if (result)
            StatusText.Text = "Обои успешно установлены на рабочий стол Windows.";
        else
            StatusText.Text = "Windows не смогла установить это изображение как обои.";
    }

    private void SetAccent(string hex, string name)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        brush.Freeze();
        Application.Current.Resources["AccentBrush"] = brush;
        AccentName.Text = $"Выбран: {name}";
        StatusText.Text = $"Акцент интерфейса изменён: {name}.";
    }

    private void AccentPurple_Click(object sender, RoutedEventArgs e) => SetAccent("#A78BFA", "фиолетовый");
    private void AccentBlue_Click(object sender, RoutedEventArgs e) => SetAccent("#5EC8E5", "голубой");
    private void AccentGreen_Click(object sender, RoutedEventArgs e) => SetAccent("#71D6A0", "зелёный");
    private void AccentPink_Click(object sender, RoutedEventArgs e) => SetAccent("#F19AB8", "розовый");

    private void WallpaperNav_Click(object sender, RoutedEventArgs e) =>
        StatusText.Text = "Раздел обоев открыт.";

    private void WidgetsNav_Click(object sender, RoutedEventArgs e) =>
        MessageBox.Show("Модуль виджетов добавим в следующей версии.", "MyDesktop Studio");

    private void ThemesNav_Click(object sender, RoutedEventArgs e) =>
        MessageBox.Show("Сохранение и переключение тем появится в следующей версии.", "MyDesktop Studio");

    private void SettingsNav_Click(object sender, RoutedEventArgs e) =>
        MessageBox.Show("Настройки приложения появятся в следующей версии.", "MyDesktop Studio");
}
