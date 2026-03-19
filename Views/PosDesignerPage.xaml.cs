namespace POSChatGPT.Views;
using POSChatGPT.ViewModels;
public partial class PosDesignerPage : ContentPage
{
	private readonly PosDesignerViewModel _viewModel;
    public PosDesignerPage(PosDesignerViewModel viewModel)
	{

		InitializeComponent();
        BindingContext = viewModel;
        _viewModel = viewModel;

    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeAsync();
    }

}