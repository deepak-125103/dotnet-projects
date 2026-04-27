using Microsoft.Extensions.Hosting;
using Velvet_Brew.ViewModels;

namespace Velvet_Brew.Pages;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}
	private async void OnLoginClicked(object sender, EventArgs e)
	{
		LoaderLayout.IsVisible = true;

		await Task.Delay(1000); // simulate processing(optional)

		string username = usernameEntry.Text;
		string password = passwordEntry.Text;

        // Example validation
        if (username == "Deepak" && password == "1234")
		{
            // Login success -> Navigate to the main page
            var homePage = App.Current.Handler.MauiContext.Services.GetService<HomePage>();
            Application.Current.MainPage = new NavigationPage(homePage);
		
        }
		else
		{
			DisplayAlert("Login Failed", "Please enter both username and password.", "OK");
        }
    }
}