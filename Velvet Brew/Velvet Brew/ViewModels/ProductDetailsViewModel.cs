using Velvet_Brew.Models;
using Velvet_Brew.Services;

public class ProductDetailsViewModel : BaseViewModel, IQueryAttributable
{
    private readonly ICartService _cartService;
    public FoodItem Product { get; private set; }
    public int SelectedQuantity { get; set; } = 1;

    public Command AddToCartCommand { get; }

    public ProductDetailsViewModel(ICartService cartService)
    {
        _cartService = cartService;
        AddToCartCommand = new Command(() => _cartService.Add(Product, SelectedQuantity));
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        Product = query["Product"] as FoodItem;
        OnPropertyChanged(nameof(Product));
    }
}