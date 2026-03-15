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
        private string? name; // { get; set; }
        [ObservableProperty]
        private string? imageSource; // { get; set; }
        [ObservableProperty]
        private bool isRemovable; // { get; set; }

        public bool HasImage => !string.IsNullOrEmpty(ImageSource);
    }
}
