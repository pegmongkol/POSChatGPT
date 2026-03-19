using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSChatGPT.Models
{
    public partial class FeatureCategory : ObservableObject
    {
        [ObservableProperty]
        private int id;

        [ObservableProperty]
        private string? title; // { get; set; }

        [ObservableProperty]
        private bool isSelected; // { get; set; }
    }
}
