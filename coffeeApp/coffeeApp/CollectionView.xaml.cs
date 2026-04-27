using coffeeApp.Models;
using System.Collections.ObjectModel;

namespace coffeeApp;

public partial class CollectionView : ContentPage
{
    public ObservableCollection<Coffee> Coffees { get; set; }
    public CollectionView()
	{
		InitializeComponent();

        Coffees = new ObservableCollection<Coffee>()
        {
            new Coffee{ Name = "Capuccino", Price = "$4.50", Image = "capuccino.png"},
            new Coffee{ Name = "Capuccino", Price = "$4.50", Image = "capuccino.png"},
            new Coffee{ Name = "Latte", Price = "$3.80", Image = "latte.png"},
            new Coffee{ Name = "Espresso", Price = "$3.20", Image = "espresso.png"},
            new Coffee{ Name = "Espresso", Price = "$3.20", Image = "espresso.png"},
            new Coffee{ Name = "Mocha", Price = "$4.50", Image = "mocha.png"},
            new Coffee{ Name = "Mocha", Price = "$4.50", Image = "mocha.png"},
        };
        BindingContext = this;
    }
}