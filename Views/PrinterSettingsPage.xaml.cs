using POSChatGPT.ViewModels;
namespace POSChatGPT.Views;

public partial class PrinterSettingsPage : ContentPage
{
    public PrinterSettingsPage(PrinterSettingsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

}