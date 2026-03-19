using CommunityToolkit.Mvvm.ComponentModel;


namespace POSChatGPT.Models
{
    public partial class OrderLineItem : ObservableObject
    {
        [ObservableProperty]
        private int menuItemId;

        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private decimal unitPrice;

        [ObservableProperty]
        private int quantity = 1;

        public decimal LineTotal => UnitPrice * Quantity;
        public string UnitPriceText => $"{UnitPrice:N2}";
        public string LineTotalText => $"{LineTotal:N2}";

        partial void OnQuantityChanged(int value)
        {
            OnPropertyChanged(nameof(LineTotal));
            OnPropertyChanged(nameof(LineTotalText));
        }

    }
}
