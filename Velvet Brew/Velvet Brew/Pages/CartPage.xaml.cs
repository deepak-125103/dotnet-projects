using Velvet_Brew.Models;
using System.Collections.ObjectModel;
using System.Linq;
using System.Collections.Specialized;
using System.ComponentModel;

namespace Velvet_Brew.Pages;

public partial class CartPage : ContentPage
{
	public ObservableCollection<CartItem> Orders { get; set; }

    // Exposed name matches TotalPriceXAML binding: Text="{Binding TotalPrice}"
    public string TotalPrice => $"${Orders.Sum(o => o.Price * o.Quantity):0.##}";

	public CartPage()
	{
		InitializeComponent();

		Orders = new ObservableCollection<CartItem>
		{
			new CartItem
			{
				Name = "Profiterol",
				Image = "profiterol.png",
				Price = 1m,
                Rating = 4.8,
				Quantity = 8
			},

			new CartItem
			{
				Name = "Espresso",
				Image = "espresso.png",
				Price = 2m,
				Rating = 4.7,
				Quantity = 2
			}

		};

        
        // Wire existing items
        foreach (var item in Orders)
			item.PropertyChanged += Item_PropertyChanged;

        // Ensure future adds/removes are tracked
        Orders.CollectionChanged += Orders_CollectionChanged;

        BindingContext = this;
    }

    private void Orders_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems != null)
        {
            foreach (CartItem oldItem in e.OldItems)
                oldItem.PropertyChanged -= Item_PropertyChanged;
        }

        if (e.NewItems != null)
        {
            foreach (CartItem newItem in e.NewItems)
                newItem.PropertyChanged += Item_PropertyChanged;
        }

        // Recalculate total when collection changes
        OnPropertyChanged(nameof(TotalPrice));
    }

    private void Item_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
	{
		if (e.PropertyName == nameof(CartItem.Quantity) || e.PropertyName == nameof(CartItem.Price))
			OnPropertyChanged(nameof(TotalPrice));
    }


    // Called from TapGestureRecognizer in the item template

	void OnDecrease(object sender, EventArgs e)
	{
		if (sender is VisualElement ve && ve.BindingContext is CartItem item)
		{
			if (item.Quantity > 0)
				item.Quantity--;
		}

    }

	void OnIncrease(object sender, EventArgs e)
	{
		if(sender is VisualElement ve && ve.BindingContext is CartItem item)
		{
			item.Quantity++;
        }
    }

    //private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
    //{

    //}
}