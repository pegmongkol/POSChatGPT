using Microsoft.Maui.ApplicationModel;

namespace POSChatGPT.Services
{
    public partial class ReceiptPrinterService : IReceiptPrinterService
    {
        public async Task PrintHtmlAsync(string title, string htmlFilePath)
        {
#if ANDROID
            await PrintHtmlAndroidAsync(title, htmlFilePath);
#else
        // Windows / other desktop:
        // เปิดไฟล์ HTML ให้ระบบ แล้วผู้ใช้กด Print จาก browser / viewer
        await Launcher.Default.OpenAsync(new OpenFileRequest
        {
            Title = title,
            File = new ReadOnlyFile(htmlFilePath)
        });
#endif
        }
#if ANDROID
        private partial Task PrintHtmlAndroidAsync(string title, string htmlFilePath);
#endif
    }
}
