namespace MAUI2026.Pages;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}

    private void btnLogin_Clicked(object sender, EventArgs e)
    {
		

    }

    private void btnRegister_Clicked(object sender, EventArgs e)
    {
        App.Current.MainPage = new RegisterPage();
    }
}