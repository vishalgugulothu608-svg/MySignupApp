using Microsoft.Maui.Controls;
using MySignupApp.Views;

namespace MySignupApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Register route for ProfilePage
            Routing.RegisterRoute("profile", typeof(ProfilePage));
        }
    }
}
