using Velvet_Brew.ViewModels;

namespace Velvet_Brew.Pages;

public partial class FavouritePage : ContentPage
{
    public FavouritePage(FavouriteViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm; // ✅ correct
    }
}