using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSChatGPT.Services
{
    public interface IReceiptPrinterService
    {
        Task PrintHtmlAsync(string title, string htmlFilePath);
    }
}
