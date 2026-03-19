#if ANDROID
using Android.Content;
using Android.Print;
using Application = Android.App.Application;

namespace POSChatGPT.Services;

public partial class ReceiptPrinterService
{
    private async partial Task PrintHtmlAndroidAsync(string title, string htmlFilePath)
    {
        string html = await File.ReadAllTextAsync(htmlFilePath);

        var context = Platform.CurrentActivity ?? Application.Context;
        var printManager = (PrintManager?)context.GetSystemService(Context.PrintService);

        if (printManager is null)
            return;

        var webView = new Android.Webkit.WebView(context);
        var tcs = new TaskCompletionSource<bool>();

        webView.SetWebViewClient(new InternalWebViewClient(() =>
        {
            var adapter = webView.CreatePrintDocumentAdapter(title);
            printManager.Print(title, adapter, new PrintAttributes.Builder().Build());
            tcs.TrySetResult(true);
        }));

        webView.LoadDataWithBaseURL(null, html, "text/HTML", "UTF-8", null);
        await tcs.Task;
    }

    private sealed class InternalWebViewClient : Android.Webkit.WebViewClient
    {
        private readonly Action _onFinished;

        public InternalWebViewClient(Action onFinished)
        {
            _onFinished = onFinished;
        }

        public override void OnPageFinished(Android.Webkit.WebView? view, string? url)
        {
            base.OnPageFinished(view, url);
            _onFinished.Invoke();
        }
    }
}
#endif
