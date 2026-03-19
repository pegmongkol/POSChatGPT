namespace POSChatGPT
{
    public partial class App : Application
    {
        //public App()
        //{
        //    InitializeComponent();
        //}
        public App(AppShell shell)
        {
            InitializeComponent();
            MainPage = shell;
        }
        //protected override Window CreateWindow(IActivationState? activationState)
        //{
        //    return new Window(new AppShell());
        //}
    }
}