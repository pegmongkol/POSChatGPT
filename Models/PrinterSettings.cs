using CommunityToolkit.Mvvm.ComponentModel;

namespace POSChatGPT.Models
{
    public partial class PrinterSettings : ObservableObject
    {
        [ObservableProperty]
        private string printerName = string.Empty;

        [ObservableProperty]
        private string bluetoothAddress = string.Empty;

        [ObservableProperty]
        private bool isBluetoothPrinter = true;

        public int CharsPerLine { get; set; } = 32;

        public bool IsConfigured => !string.IsNullOrWhiteSpace(BluetoothAddress);
    }
}
