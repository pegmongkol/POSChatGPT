using POSChatGPT.Views;
namespace POSChatGPT
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(MenuItemEditorPage), typeof(MenuItemEditorPage));
            Routing.RegisterRoute(nameof(PrinterSettingsPage), typeof(PrinterSettingsPage));


        }
    }
}
