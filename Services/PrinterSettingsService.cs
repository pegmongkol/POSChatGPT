using POSChatGPT.Models;

namespace POSChatGPT.Services
{
    public class PrinterSettingsService
    {
        private const string PrinterNameKey = "printer_name";
        private const string PrinterAddressKey = "printer_bluetooth_address";
        private const string CharsPerLineKey = "printer_chars_per_line";

        public PrinterSettings Load()
        {
            return new PrinterSettings
            {
                PrinterName = Preferences.Default.Get(PrinterNameKey, string.Empty),
                BluetoothAddress = Preferences.Default.Get(PrinterAddressKey, string.Empty),
                IsBluetoothPrinter = true,
                CharsPerLine = Preferences.Default.Get(CharsPerLineKey, 32)
            };
        }

        public void Save(PrinterSettings settings)
        {
            Preferences.Default.Set(PrinterNameKey, settings.PrinterName ?? string.Empty);
            Preferences.Default.Set(PrinterAddressKey, settings.BluetoothAddress ?? string.Empty);
            Preferences.Default.Set(CharsPerLineKey, settings.CharsPerLine <= 0 ? 32 : settings.CharsPerLine);
        }

        public void Clear()
        {
            Preferences.Default.Remove(PrinterNameKey);
            Preferences.Default.Remove(PrinterAddressKey);
            Preferences.Default.Remove(CharsPerLineKey);
        }
    }

}
