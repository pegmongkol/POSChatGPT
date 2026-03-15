using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSChatGPT.Models
{
    public partial class QuickActionItem : ObservableObject
    {
        [ObservableProperty]
        private string? title;
        [ObservableProperty]
        private string? subTitle;
        [ObservableProperty]
        private string? iconGlyph;  // { get; set; } = "⚙";

        [ObservableProperty]
        private bool isEnabled; // { get; set; } = true;

        public bool HasSubTitle => !string.IsNullOrWhiteSpace(SubTitle);
        public QuickActionItem()
        {
            IconGlyph = "⚙";
            IsEnabled = true;
        }

    }
}
