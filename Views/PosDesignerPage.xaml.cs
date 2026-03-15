namespace POSChatGPT.Views;

public partial class PosDesignerPage : ContentPage
{
	public PosDesignerPage()
	{
		InitializeComponent();
        BindingContext = new ViewModels.PosDesignerViewModel();

    }
}