namespace POSChatGPT.Views;
using POSChatGPT.ViewModels;
public partial class MenuItemEditorPage : ContentPage
{
    public MenuItemEditorPage(MenuItemEditorViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

}