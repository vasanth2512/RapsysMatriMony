namespace RapsysApp.Pages;

public partial class LogInPage : ContentPage
{
	public LogInPage()
	{
		InitializeComponent();
	}

    private void LogIn_Clicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync(nameof(UserLogInPage));
    }

    private void CreateUser_Clicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync(nameof(RegisterPage));
    }
}