namespace RapsysApp.Pages;

public partial class SuccessPage : ContentPage
{
	public SuccessPage()
	{
		InitializeComponent();

        successlist.ItemsSource = SuccessData.GetSuccessList();

    }
}