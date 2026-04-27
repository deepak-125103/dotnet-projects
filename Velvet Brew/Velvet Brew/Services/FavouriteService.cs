using Velvet_Brew.Models;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui.ApplicationModel;

namespace Velvet_Brew.Services;

public class FavouriteService
{
    public ObservableCollection<FoodItem> Favourites { get; } = new();

    public void Toggle(FoodItem item)
    {
        if (item == null) return;

        var existing = Favourites.FirstOrDefault(f => f.Id == item.Id);

        if(existing != null)
        {
            existing.IsFavorite = false;
            Favourites.Remove(existing);
        }
        else
        {
            item.IsFavorite = true;

            if (!Favourites.Contains(item))
                Favourites.Add(item);
        }
    }
}