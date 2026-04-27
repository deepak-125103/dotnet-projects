using Velvet_Brew.Models;
using Velvet_Brew.ViewModels;



namespace Velvet_Brew.Pages;


public partial class HomePage : ContentPage
{
	public HomePage(HomeViewModel vm)
	{

		InitializeComponent();

		BindingContext = vm;
	}



    private async void OpenCartPage(object sender, TappedEventArgs e)
    {
		// await DisplayAlert("Cart", "Cart page open kar rahe hain", "OK");

		// 👉 future me:
		//await Navigation.PushAsync(new ProfilePage(new ProfileViewModel()));
		if(Shell.Current != null)
		{
			await Shell.Current.GoToAsync(nameof(CartPage));
			return;
		}
		var page = new CartPage();
		if (Navigation != null)
			await Navigation.PushAsync(page);
		else
			Application.Current.MainPage = new NavigationPage();
    }

    private async void TapCoffee_Tapped(object sender, TappedEventArgs tp)
	{
		await DisplayAlert("COFFEE", "injoy your coffee", "ok");
	}



	private async void SizeTapped(object sender, TappedEventArgs e)
	{
		var selectedBorder = sender as Border;
		if (selectedBorder == null) return;
		var parentLayout = selectedBorder.Parent as HorizontalStackLayout;
		if (parentLayout == null) return;

		foreach (var child in parentLayout.Children)
		{
			if (child is Border border)
			{
				border.BackgroundColor = Colors.Transparent;
				border.Stroke = Color.FromArgb("#8D6E63");
				border.StrokeThickness = 1;

				var lbl = border.Content as Label;
				if(lbl != null)
					lbl.TextColor = Color.FromArgb("#8D6E63");
			}
		}

		selectedBorder.BackgroundColor = Color.FromArgb("#8D6E63");
		selectedBorder.StrokeThickness = 0;

		var selectedLabel = selectedBorder.Content as Label;
		if(selectedLabel != null)
			selectedLabel.TextColor = Colors.White;

	}

	private async void OpenProductDetails(object sender, TappedEventArgs e)
	{

		if (sender is not VisualElement element) return;

		if (element.BindingContext is not FoodItem selectedCoffee)
			return;



		var page = new ProductDetailsPage
		{
			Item = selectedCoffee
		};
		
		await Navigation.PushAsync(page);



  //      var page = new ProductDetailsPage { Item = selectedCoffee };
		//if (Navigation is not null)
		//{
		//	await Navigation.PushAsync(page);
		//}
		//else
		//{
		//	Application.Current.MainPage = new NavigationPage(page);
		//}
	}

	private async void Openfavouritepage(object sender, TappedEventArgs e)
	{
		if (Shell.Current is not null)
		{
			await Shell.Current.GoToAsync(nameof(FavouritePage));
			return;
		}
        var page = App.Current.Handler.MauiContext.Services.GetService<FavouritePage>();
        if (Navigation is not null)
		{
			await Navigation.PushAsync(page);
		}
		else
		{
			await DisplayAlert("Navigation unavailable", "Unable to open favourites page.", "OK");
		}
	}
    private async void OpenProfilePage(object sender, EventArgs e)
    {

		await Navigation.PushAsync(new ProfilePage(new ProfileViewModel()));
	}

}