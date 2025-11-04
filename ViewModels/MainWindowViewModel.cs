using Avalonia.Media.Imaging;
using System.IO;
using Avalonia.Controls;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using QRCoder;

namespace QRCodeAvalonia.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty] private string _text = "";
    [ObservableProperty] private Bitmap? _bitmap = null;

    public void GenerateQrCode(object? obj)
    {
        if (obj is Image image)
        {
            var qrGenerator = new QRCodeGenerator();
            var qrCodeData = qrGenerator.CreateQrCode(Text, QRCodeGenerator.ECCLevel.Q);
            var qrCode = new PngByteQRCode(qrCodeData);
            byte[] pngBytes = qrCode.GetGraphic(5);
            var memoryStream = new MemoryStream(pngBytes);
            image.Source = new Bitmap(memoryStream);
        }
        
        
    }
    
}