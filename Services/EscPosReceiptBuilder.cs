using ESCPOS_NET.Emitters;
using POSChatGPT.Models;
using System.Text;

namespace POSChatGPT.Services
{
    public class EscPosReceiptBuilder
    {
        public byte[] BuildReceipt(
            string storeName,
            string orderNo,
            DateTime printedAt,
            IReadOnlyCollection<OrderLineItem> items,
            int charsPerLine = 32)
        {
            var e = new EPSON();
            var bytes = new List<byte>();

            var layout = ReceiptLayout.Create(charsPerLine);

            decimal subtotal = items.Sum(x => x.LineTotal);
            decimal vat = Math.Round(subtotal * 0.07m, 2);
            decimal grandTotal = subtotal;

            bytes.AddRange(e.Initialize());
            bytes.AddRange(e.CenterAlign());
            bytes.AddRange(e.SetStyles(PrintStyle.Bold | PrintStyle.DoubleHeight | PrintStyle.DoubleWidth));
            bytes.AddRange(e.PrintLine(storeName));
            bytes.AddRange(e.SetStyles(PrintStyle.None));
            bytes.AddRange(e.PrintLine("ใบเสร็จรับเงิน / RECEIPT"));
            bytes.AddRange(e.PrintLine($"เลขที่: {orderNo}"));
            bytes.AddRange(e.PrintLine($"วันที่: {printedAt:dd/MM/yyyy HH:mm:ss}"));
            bytes.AddRange(e.PrintLine(layout.Separator));

            bytes.AddRange(e.LeftAlign());

            foreach (var item in items)
            {
                foreach (var nameLine in WrapText(item.Name, layout.LineWidth))
                    bytes.AddRange(e.PrintLine(nameLine));

                var left = $"{item.Quantity} x {item.UnitPrice:N2}";
                var right = $"{item.LineTotal:N2}";
                bytes.AddRange(e.PrintLine(FormatTwoColumns(left, right, layout.LeftValueWidth, layout.RightValueWidth)));
            }

            bytes.AddRange(e.PrintLine(layout.Separator));
            bytes.AddRange(e.PrintLine(FormatTwoColumns("รวม", $"{subtotal:N2}", layout.LeftValueWidth, layout.RightValueWidth)));
            bytes.AddRange(e.PrintLine(FormatTwoColumns("VAT 7%", $"{vat:N2}", layout.LeftValueWidth, layout.RightValueWidth)));

            bytes.AddRange(e.SetStyles(PrintStyle.Bold));
            bytes.AddRange(e.PrintLine(FormatTwoColumns("ยอดสุทธิ", $"{grandTotal:N2}", layout.LeftValueWidth, layout.RightValueWidth)));
            bytes.AddRange(e.SetStyles(PrintStyle.None));

            bytes.AddRange(e.PrintLine(layout.Separator));
            bytes.AddRange(e.CenterAlign());
            bytes.AddRange(e.PrintLine("ขอบคุณที่ใช้บริการ"));
            bytes.AddRange(e.PrintLine(""));

            bytes.AddRange(e.FeedLines(4));
            bytes.AddRange(e.PartialCut());
            return bytes.ToArray();
        }

        private static string FormatTwoColumns(string left, string right, int leftWidth, int rightWidth)
        {
            left ??= string.Empty;
            right ??= string.Empty;

            if (left.Length > leftWidth)
                left = left[..leftWidth];

            if (right.Length > rightWidth)
                right = right[^rightWidth..];

            return left.PadRight(leftWidth) + right.PadLeft(rightWidth);
        }

        private static IReadOnlyList<string> WrapText(string text, int maxWidth)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new[] { string.Empty };

            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var lines = new List<string>();
            var current = new StringBuilder();

            foreach (var word in words)
            {
                if (word.Length > maxWidth)
                {
                    if (current.Length > 0)
                    {
                        lines.Add(current.ToString());
                        current.Clear();
                    }

                    int index = 0;
                    while (index < word.Length)
                    {
                        int len = Math.Min(maxWidth, word.Length - index);
                        lines.Add(word.Substring(index, len));
                        index += len;
                    }

                    continue;
                }

                if (current.Length == 0)
                {
                    current.Append(word);
                    continue;
                }

                if (current.Length + 1 + word.Length <= maxWidth)
                {
                    current.Append(' ').Append(word);
                }
                else
                {
                    lines.Add(current.ToString());
                    current.Clear();
                    current.Append(word);
                }
            }

            if (current.Length > 0)
                lines.Add(current.ToString());

            return lines.Count > 0 ? lines : new[] { text[..Math.Min(text.Length, maxWidth)] };
        }

        private sealed record ReceiptLayout(int LineWidth, int LeftValueWidth, int RightValueWidth)
        {
            public string Separator => new('-', LineWidth);

            public static ReceiptLayout Create(int charsPerLine)
            {
                // 58mm ≈ 32 chars, 80mm ≈ 48 chars (Font A)
                if (charsPerLine >= 48)
                    return new ReceiptLayout(48, 30, 18);

                return new ReceiptLayout(32, 20, 12);
            }
        }
    }
}
