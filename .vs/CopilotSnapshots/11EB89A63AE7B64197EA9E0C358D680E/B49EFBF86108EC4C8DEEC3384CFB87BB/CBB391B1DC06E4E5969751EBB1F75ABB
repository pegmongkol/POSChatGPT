using POSChatGPT.Models;

namespace POSChatGPT.Services
{
    public class EscPosPrinterService : IEscPosPrinterService
    {
        public async Task<IReadOnlyList<PrinterDeviceInfo>> GetPairedBluetoothPrintersAsync()
        {
#if WINDOWS
            var selector = Windows.Devices.Bluetooth.BluetoothDevice.GetDeviceSelectorFromPairingState(true);
            var devices = await Windows.Devices.Enumeration.DeviceInformation.FindAllAsync(selector);

            return devices
                .Select(d => new PrinterDeviceInfo
                {
                    Name = string.IsNullOrWhiteSpace(d.Name) ? "Unknown" : d.Name,
                    Address = d.Id
                })
                .Where(x => !string.IsNullOrWhiteSpace(x.Address))
                .OrderBy(x => x.Name)
                .ToList();
#else
            IReadOnlyList<PrinterDeviceInfo> result = Array.Empty<PrinterDeviceInfo>();
            return await Task.FromResult(result);
#endif
        }

        public Task PrintReceiptAsync(
            string printerAddress,
            string storeName,
            string orderNo,
            DateTime printedAt,
            IReadOnlyCollection<OrderLineItem> items,
            int charsPerLine = 32)
        {
            throw new NotSupportedException("ESC/POS Bluetooth version นี้รองรับ Android ก่อน");
        }
    }
}
