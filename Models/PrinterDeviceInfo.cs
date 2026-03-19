namespace POSChatGPT.Models
{
    public class PrinterDeviceInfo
    {
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public override string ToString() => $"{Name} ({Address})";
    }

}
