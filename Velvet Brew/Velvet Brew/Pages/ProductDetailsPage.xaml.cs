using Velvet_Brew.Models;


namespace Velvet_Brew.Pages;

[QueryProperty(nameof(Item), "Item")]

public partial class ProductDetailsPage : ContentPage
{
    public FoodItem Item { get; set; }

    public ProductDetailsPage()
    { 
        InitializeComponent();  
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (Item != null)
        {
            CoffeeName.Text = Item.Name;
            CoffeeImage.Source = Item.Image;
        }
    }
}


