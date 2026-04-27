using Microsoft.Maui.Media;
namespace Velvet_Brew.Pages;
public partial class Dashboard : ContentPage
{
	public Dashboard()
	{
		InitializeComponent();
	}
	private async void OnCameraClicked(object sender, EventArgs c)
	{
		try
		{
			if (MediaPicker.Default.IsCaptureSupported)
			{
				var photo = await MediaPicker.Default.CapturePhotoAsync();
				if (photo != null)
				{
					var stream = await photo.OpenReadAsync();
					CapturedImage.Source = ImageSource.FromStream(() => stream);
				}
			}
		}
		catch(Exception ex)
		{
			await DisplayAlert("Error", ex.Message, "Ok");
		}
	}
}