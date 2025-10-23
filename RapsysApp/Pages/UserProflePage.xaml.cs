using System.Collections;

namespace RapsysApp.Pages;

public partial class UserProflePage : ContentPage
{
	public UserProflePage()
	{
		InitializeComponent();

		profilelist.ItemsSource = SuccessData.GetSuccessList();
        UpdateButtonVisibility();
    }

    private void Callbtn_Tapped(object sender, TappedEventArgs e)
    {
        DisplayAlert("Action","Call Button Clicked","Ok");
    }

    private void Whatsapp_Tapped(object sender, TappedEventArgs e)
    {
        DisplayAlert("Action", "WhatsApp Button Clicked", "Ok");
    }

    private void Leftbtn_Tapped(object sender, TappedEventArgs e)
    {
        if(profilelist.Position > 0)
        {
            profilelist.Position -= 1;
        }
        UpdateButtonVisibility();
    }

    private void Rightbtn_Tapped(object sender, TappedEventArgs e)
    {
        if(profilelist.Position < profilelist.ItemsSource.Cast<object>().Count()-1)
        {
            profilelist.Position += 1;
        }
        UpdateButtonVisibility();
    }

    private void UpdateButtonVisibility()
    {
        var list = profilelist.ItemsSource as IList;
        if (list == null || list.Count == 0)
        {
            leftswipe.IsVisible = false;
            rightswipe.IsVisible = false;
            return;
        }

        leftswipe.IsVisible = profilelist.Position > 0;
        rightswipe.IsVisible = profilelist.Position < list.Count - 1;
    }
}