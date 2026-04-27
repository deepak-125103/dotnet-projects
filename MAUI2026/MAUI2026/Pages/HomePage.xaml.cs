namespace MAUI2026.Pages;

public partial class HomePage : ContentPage
{
	public HomePage()
	{
		InitializeComponent();
	}

    private void btnGetStarted_Clicked(object sender, EventArgs e)
    {
		App.Current.MainPage = new LoginPage();
    }
}