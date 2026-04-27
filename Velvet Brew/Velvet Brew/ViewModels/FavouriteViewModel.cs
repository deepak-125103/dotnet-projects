using System.Collections.ObjectModel;
using Velvet_Brew.Models;
using Velvet_Brew.Services;

namespace Velvet_Brew.ViewModels
{
    public class FavouriteViewModel 
    {
        public ObservableCollection<FoodItem> Favourites { get; }

        public FavouriteViewModel(FavouriteService service)
        {
            Favourites = service.Favourites;
        }
    }
}