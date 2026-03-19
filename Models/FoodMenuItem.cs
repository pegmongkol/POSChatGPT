using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSChatGPT.Models
{
    public partial class FoodMenuItem : ObservableObject
    {
        [ObservableProperty]
        private int id;

        [ObservableProperty]
        private int categoryId;

        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private string imageSource = string.Empty;

        [ObservableProperty]
        private decimal price;

        [ObservableProperty]
        private int sortOrder;

        [ObservableProperty]
        private bool isRemovable = true;

        [ObservableProperty]
        private bool isPlaceholder;

        public bool HasImage => !string.IsNullOrWhiteSpace(ImageSource);
        public string PriceText => Price > 0 ? $"฿ {Price:N2}" : string.Empty;

    }
}
