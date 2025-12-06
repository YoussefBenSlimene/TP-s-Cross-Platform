namespace TP6
{
    public partial class App : Application
    {
        public static IServiceProvider Services { get; private set; } = null!;

        public App(IServiceProvider services)
        {
            Services = services;
            InitializeComponent();
            MainPage = new AppShell();
        }
    }
}
