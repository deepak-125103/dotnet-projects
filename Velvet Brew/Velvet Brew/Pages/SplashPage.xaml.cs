

namespace Velvet_Brew.Pages;

public partial class SplashPage : ContentPage
{
	public SplashPage()
	{
		InitializeComponent();
	}

    protected override async void OnAppearing()
    {
       base.OnAppearing();
        StartAnimation();
    }

    private async void StartAnimation()
    {
        await Task.Delay(100);

        SplashImage.Opacity = 0;
        SplashImage.Scale = 1;

        await Task.WhenAll(
            SplashImage.FadeTo(1, 800),
            SplashImage.ScaleTo(1, 800)
        );

        await SplashImage.ScaleTo(1.02, 200);

        Application.Current.MainPage = new AppShell();
    }
}