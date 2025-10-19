using Microsoft.Maui.Controls;

namespace MySignupApp.Views
{
    [QueryProperty(nameof(Username), "username")]
    [QueryProperty(nameof(Email), "email")]
    public partial class ProfilePage : ContentPage
    {
        private string username;
        private string email;

        public string Username
        {
            set
            {
                username = value;
                UsernameLabel.Text = username;
            }
        }

        public string Email
        {
            set
            {
                email = value;
                EmailLabel.Text = email;
            }
        }

        public ProfilePage()
        {
            InitializeComponent();
        }

        private async void OnSignOutClicked(object sender, EventArgs e)
        {
            // Navigate back to Signup Page
            await Shell.Current.GoToAsync("///signup");
        }
    }
}
