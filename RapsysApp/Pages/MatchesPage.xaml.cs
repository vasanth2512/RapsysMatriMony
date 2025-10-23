namespace RapsysApp.Pages;

public partial class MatchesPage : ContentPage
{
	
	public MatchesPage()
	{
		InitializeComponent();

        Profilelist.ItemsSource = SuccessData.GetSuccessList();
    }

    private void whatsappicon_Tapped(object sender, TappedEventArgs e)
    {
        Shell.Current.DisplayAlert("WhatsApp", "WhatsApp icon tapped!", "OK");
    }

    private void callicon_Tapped(object sender, TappedEventArgs e)
    {
        Shell.Current.DisplayAlert("Call", "Call icon tapped!", "OK");
    }

    private void Profilelist_Tapped(object sender, TappedEventArgs e)
    {
        Shell.Current.GoToAsync(nameof(UserProflePage));
    }
}