using System.Text;
using POSChatGPT.Models;

namespace POSChatGPT.Services
{
    public class ReceiptHtmlBuilder
    {
        public string BuildReceiptHtml(
            string storeName,
            string orderNo,
            DateTime printedAt,
            IReadOnlyCollection<OrderLineItem> items)
        {
            decimal subtotal = items.Sum(x => x.LineTotal);
            decimal vat = Math.Round(subtotal * 0.07m, 2);
            decimal grandTotal = subtotal;

            var sb = new StringBuilder();

            sb.Append("""
                <!DOCTYPE html>
                <html lang="th">
                <head>
                <meta charset="utf-8">
                <meta name="viewport" content="width=device-width,initial-scale=1">
                <title>Receipt</title>
                <style>
                body { font-family: Tahoma, Arial, sans-serif; margin: 0; padding: 0; color: #111; }
                .receipt { width: 320px; margin: 0 auto; padding: 16px; }
                .center { text-align: center; }
                hr { border: none; border-top: 1px dashed #999; margin: 10px 0; }
                table { width: 100%; border-collapse: collapse; font-size: 12px; }
                td { padding: 4px 0; vertical-align: top; }
                .right { text-align: right; }
                .bold { font-weight: bold; }
                .small { font-size: 12px; }
                .total { font-size: 16px; font-weight: bold; }
                @media print {
                  body { margin: 0; }
                  .receipt { width: 80mm; padding: 8px; }
                }
                </style>
                </head>
                <body>
                <div class="receipt">
                """);

            sb.Append($"""
                <div class="center bold" style="font-size:18px;">{storeName}</div>
                <div class="center small">ใบเสร็จรับเงิน / Receipt</div>
                <div class="center small">เลขที่: {orderNo}</div>
                <div class="center small">วันที่: {printedAt:dd/MM/yyyy HH:mm:ss}</div>
                <hr />
                <table>
                <tbody>
                """);

            foreach (var item in items)
            {
                sb.Append($"""
                    <tr>
                        <td>{item.Name}<br><span class="small">{item.Quantity} x {item.UnitPrice:N2}</span></td>
                        <td class="right">{item.LineTotal:N2}</td>
                    </tr>
                    """);
                                }

                sb.Append($"""
                    </tbody>
                    </table>
                    <hr />
                    <table>
                    <tr><td>รวม</td><td class="right">{subtotal:N2}</td></tr>
                    <tr><td>VAT 7%</td><td class="right">{vat:N2}</td></tr>
                    <tr><td class="bold">ยอดสุทธิ</td><td class="right total">{grandTotal:N2}</td></tr>
                    </table>
                    <hr />
                    <div class="center small">ขอบคุณที่ใช้บริการ</div>
                    </div>
                    </body>
                    </html>
                """);

            return sb.ToString();
        }

        public async Task<string> SaveReceiptHtmlAsync(string html, string fileNamePrefix = "receipt")
        {
            string fileName = $"{fileNamePrefix}_{DateTime.Now:yyyyMMdd_HHmmss}.html";
            string fullPath = Path.Combine(FileSystem.CacheDirectory, fileName);
            await File.WriteAllTextAsync(fullPath, html, Encoding.UTF8);
            return fullPath;
        }

    }
}
