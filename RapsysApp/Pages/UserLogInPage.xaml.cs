namespace RapsysApp.Pages;

public partial class UserLogInPage : ContentPage
{
	public UserLogInPage()
	{ 
		InitializeComponent();
        eyeimage.Source = "eye.png";
        password.IsPassword = true;

    }

    private void EyeIcon_Tapped(object sender, TappedEventArgs e)
    {
        password.IsPassword = !password.IsPassword;

        eyeimage.Source = password.IsPassword ? "eye.png" : "closeeye.png";
    }

    private void LoginBtn_Clicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync($"//{nameof(HomePage)}");
    }
}