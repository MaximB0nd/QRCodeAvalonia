using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Interactivity;
using QRCodeAvalonia.ViewModels;

namespace QRCodeAvalonia.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnGenerate_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            vm.GenerateQrCode(QrImage);
        }
    }
}