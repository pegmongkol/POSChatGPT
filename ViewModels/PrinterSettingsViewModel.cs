using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using POSChatGPT.Models;
using POSChatGPT.Services;
using System.Collections.ObjectModel;

namespace POSChatGPT.ViewModels
{
    public partial class PrinterSettingsViewModel : ObservableObject
    {
        private const string Paper58Label = "58mm (32 ตัวอักษร)";
        private const string Paper80Label = "80mm (48 ตัวอักษร)";

        private readonly IEscPosPrinterService _printerService;
        private readonly PrinterSettingsService _settingsService;

        [ObservableProperty]
        private string selectedPrinterName = string.Empty;

        [ObservableProperty]
        private string selectedPrinterAddress = string.Empty;

        public string SelectedPaperSize { get; set; } = Paper58Label;

        public ObservableCollection<PrinterDeviceInfo> Devices { get; } = new();
        public IReadOnlyList<string> PaperSizes { get; } = new[] { Paper58Label, Paper80Label };

        public PrinterSettingsViewModel(
            IEscPosPrinterService printerService,
            PrinterSettingsService settingsService)
        {
            _printerService = printerService;
            _settingsService = settingsService;

            var settings = _settingsService.Load();
            SelectedPrinterName = settings.PrinterName;
            SelectedPrinterAddress = settings.BluetoothAddress;
            SelectedPaperSize = settings.CharsPerLine >= 48 ? Paper80Label : Paper58Label;
        }

        [RelayCommand]
        private async Task LoadDevicesAsync()
        {
            Devices.Clear();

            var devices = await _printerService.GetPairedBluetoothPrintersAsync();
            foreach (var item in devices)
                Devices.Add(item);
        }

        [RelayCommand]
        private void SelectDevice(PrinterDeviceInfo? item)
        {
            if (item is null)
                return;

            SelectedPrinterName = item.Name;
            SelectedPrinterAddress = item.Address;
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(SelectedPrinterAddress))
            {
                await Shell.Current.DisplayAlert("แจ้งเตือน", "กรุณาเลือกเครื่องพิมพ์", "ตกลง");
                return;
            }

            _settingsService.Save(new PrinterSettings
            {
                PrinterName = SelectedPrinterName,
                BluetoothAddress = SelectedPrinterAddress,
                CharsPerLine = SelectedPaperSize == Paper80Label ? 48 : 32
            });

            await Shell.Current.DisplayAlert("สำเร็จ", "บันทึกเครื่องพิมพ์แล้ว", "ตกลง");
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        private void Clear()
        {
            _settingsService.Clear();
            SelectedPrinterName = string.Empty;
            SelectedPrinterAddress = string.Empty;
            SelectedPaperSize = Paper58Label;
        }
    }
}