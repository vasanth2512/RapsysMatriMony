namespace RapsysApp.Pages;

public partial class HomePage : ContentPage
{
	public HomePage()
	{
		InitializeComponent();
		BindingContext = this;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        successdata.ItemsSource = Loadsuccess();

        imagesdata.ItemsSource = new List<string>{"mar","marr","marriage"};

        shortlistdata.ItemsSource = Loadsuccess();
    }

	#region  Success stories 

	private List<Success> Loadsuccess()
	{
		return new List<Success>{

			new Success { SuccessId = 1, SuccessName = "John and Nagalakshmi" ,Date = "21 Jan, 2024" ,SuccessImage = "succuss.jpg"},
			new Success { SuccessId = 2, SuccessName = "Ravi and Suma" ,Date = "15 Feb, 2024" ,SuccessImage = "succuss.jpg"},
			new Success { SuccessId = 3, SuccessName = "Karthik and Anitha" ,Date = "10 Mar, 2024" ,SuccessImage = "succuss.jpg"},
			new Success { SuccessId = 4, SuccessName = "Arun and Priya" ,Date = "05 Apr, 2024" ,SuccessImage = "succuss.jpg"},
			new Success { SuccessId = 5, SuccessName = "Vijay and Meena" ,Date = "22 May, 2024" ,SuccessImage = "succuss.jpg"},
			new Success { SuccessId = 6, SuccessName = "Suresh and Latha" ,Date = "30 Jun, 2024" ,SuccessImage = "succuss.jpg"},
			new Success { SuccessId = 7, SuccessName = "Ajay and Kavitha" ,Date = "18 Jul, 2024" ,SuccessImage = "succuss.jpg"},
			new Success { SuccessId = 8, SuccessName = "Manoj and Divya" ,Date = "12 Aug, 2024" ,SuccessImage = "succuss.jpg"},
			new Success { SuccessId = 9, SuccessName = "Ramesh and Anjali" ,Date = "25 Sep, 2024" ,SuccessImage = "succuss.jpg"},
			new Success { SuccessId = 10, SuccessName = "Kiran and Sneha" ,Date = "14 Oct, 2024" ,SuccessImage = "succuss.jpg"},

        };
	}


    #endregion

    private void AppProfile_Clicked(object sender, EventArgs e)
    {
		Shell.Current.GoToAsync(nameof(ShortlistPage));
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
		Shell.Current.GoToAsync(nameof(SuccessPage));
    }
}