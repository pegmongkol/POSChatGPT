using POSChatGPT.Models;

namespace POSChatGPT.Services
{
    public interface IEscPosPrinterService
    {
        Task<IReadOnlyList<PrinterDeviceInfo>> GetPairedBluetoothPrintersAsync();
        Task PrintReceiptAsync(
            string printerAddress,
            string storeName,
            string orderNo,
            DateTime printedAt,
            IReadOnlyCollection<OrderLineItem> items,
            int charsPerLine = 32);
    }

}
