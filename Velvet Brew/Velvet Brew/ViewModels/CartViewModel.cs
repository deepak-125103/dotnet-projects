using System.Collections.ObjectModel;
using Velvet_Brew.Models;
using Velvet_Brew.Services;

namespace Velvet_Brew.ViewModels
{
    public class CartViewModel : BaseViewModel
    {
        private readonly ICartService _cartService;
        public ObservableCollection<CartItem> Orders => _cartService.Orders;
        public decimal TotalPrice => _cartService.Total;

        public Command<string> IncreaseCommand { get; }
        public Command<string> DecreaseCommand { get; }
        public Command<string> RemoveCommand { get; }

        public CartViewModel(ICartService cartService)
        {
            _cartService = cartService;

            // Refresh TotalPrice whenever the collection changes
            _cartService.Orders.CollectionChanged += (s, e) => OnPropertyChanged(nameof(TotalPrice));

            IncreaseCommand = new Command<string>(id => _cartService.UpdateQuantity(id,1));
            DecreaseCommand = new Command<string>(id => _cartService.UpdateQuantity(id,-1));
            RemoveCommand = new Command<string>(id => _cartService.Remove(id));
        }
    }
}
