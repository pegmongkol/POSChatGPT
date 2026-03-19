#if ANDROID
using Android.Bluetooth;
using Java.Util;
using POSChatGPT.Models;
using POSChatGPT.Services;
using POSChatGPT.Platforms.Android;

namespace POSChatGPT.Platforms.Android.Services
{
    public class EscPosPrinterService : IEscPosPrinterService
    {
        private readonly EscPosReceiptBuilder _receiptBuilder;

        public EscPosPrinterService(EscPosReceiptBuilder receiptBuilder)
        {
            _receiptBuilder = receiptBuilder;
        }
        public async Task<IReadOnlyList<PrinterDeviceInfo>> GetPairedBluetoothPrintersAsync()
        {
            await EnsureBluetoothPermissionsAsync();

            var adapter = BluetoothAdapter.DefaultAdapter;
            if (adapter is null)
                return Array.Empty<PrinterDeviceInfo>();

            var bonded = adapter.BondedDevices;
            if (bonded is null || bonded.Count == 0)
                return Array.Empty<PrinterDeviceInfo>();

            return bonded
                .Select(x => new PrinterDeviceInfo
                {
                    Name = x.Name ?? "Unknown",
                    Address = x.Address ?? string.Empty
                })
                .Where(x => !string.IsNullOrWhiteSpace(x.Address))
                .OrderBy(x => x.Name)
                .ToList();
        }

        public async Task PrintReceiptAsync(
            string printerAddress,
            string storeName,
            string orderNo,
            DateTime printedAt,
            IReadOnlyCollection<OrderLineItem> items,
            int charsPerLine = 32)
        {
            await EnsureBluetoothPermissionsAsync();

            if (string.IsNullOrWhiteSpace(printerAddress))
                throw new InvalidOperationException("ยังไม่ได้ตั้งค่าเครื่องพิมพ์");

            var adapter = BluetoothAdapter.DefaultAdapter
                ?? throw new InvalidOperationException("อุปกรณ์นี้ไม่มี Bluetooth");

            var device = adapter.GetRemoteDevice(printerAddress)
                ?? throw new InvalidOperationException("ไม่พบเครื่องพิมพ์ Bluetooth");

            var sppUuid = UUID.FromString("00001101-0000-1000-8000-00805F9B34FB");
            using var socket = device.CreateRfcommSocketToServiceRecord(sppUuid);

            if (adapter.IsDiscovering)
                adapter.CancelDiscovery();

            await Task.Run(() =>
            {
                socket.Connect();

                var data = _receiptBuilder.BuildReceipt(
                    storeName,
                    orderNo,
                    printedAt,
                    items,
                    charsPerLine);

                using var stream = socket.OutputStream;
                stream.Write(data, 0, data.Length);
                stream.Flush();
            });
        }

        private static async Task EnsureBluetoothPermissionsAsync()
        {
            var connectStatus = await Permissions.CheckStatusAsync<BluetoothConnectPermission>();
            if (connectStatus != PermissionStatus.Granted)
                connectStatus = await Permissions.RequestAsync<BluetoothConnectPermission>();

            var scanStatus = await Permissions.CheckStatusAsync<BluetoothScanPermission>();
            if (scanStatus != PermissionStatus.Granted)
                scanStatus = await Permissions.RequestAsync<BluetoothScanPermission>();

            if (connectStatus != PermissionStatus.Granted)
                throw new UnauthorizedAccessException("ไม่ได้รับสิทธิ์ BLUETOOTH_CONNECT");

            if (scanStatus != PermissionStatus.Granted)
                throw new UnauthorizedAccessException("ไม่ได้รับสิทธิ์ BLUETOOTH_SCAN");
        }
    }
}
#endif