
using RapsysApp.Pages;

namespace RapsysApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            RegisterPages();
        }

        private void RegisterPages()
        {
            Routing.RegisterRoute(nameof(LogInPage), typeof(LogInPage));
            Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
            Routing.RegisterRoute(nameof(UserLogInPage), typeof(UserLogInPage));
            Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
            Routing.RegisterRoute(nameof(ShortlistPage), typeof(ShortlistPage));
            Routing.RegisterRoute(nameof(UserProflePage), typeof(UserProflePage));
            Routing.RegisterRoute(nameof(SuccessPage), typeof(SuccessPage));
        }
    }
}
