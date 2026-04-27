using Velvet_Brew.Models;
using Velvet_Brew.Services;
using System.Windows.Input;
using System.Collections.ObjectModel;
namespace Velvet_Brew.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        private readonly ICartService _cartService;

        public ObservableCollection<FoodItem> FoodItems { get; set; }

        public ICommand ToggleFavouriteCommand { get; }

        public Command<FoodItem> QuickAddCommand { get; }

        public HomeViewModel(ICartService cartService, ProductServices productServices)
        {
            _cartService = cartService;

            FoodItems = new ObservableCollection<FoodItem>(productServices.GetProducts());

            QuickAddCommand = new Command<FoodItem>((item) => 
            {
                if (item != null)
                {
                    _cartService.Add(item);
                }
            });
        }
    }
}
