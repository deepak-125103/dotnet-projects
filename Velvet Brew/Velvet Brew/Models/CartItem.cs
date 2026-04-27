using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Velvet_Brew.Models
{
    // Inheriting from BindableObject is fine for MAUI, 
    // it gives you OnPropertyChanged() for free.
    public class CartItem : BindableObject
    {
        public string ProductId { get; set; }
        
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Image { get; set; }
        public double Rating { get; set; }

        private int _quantity;

        public int Quantity
        {
            get => _quantity;
            set  
            {
                if(_quantity != value)
                {
                    _quantity = value;
                    // Notify that Quantity changed
                    OnPropertyChanged(nameof(Quantity));
                    // Notify that TotalPrice (which depends on Quantity) also changed
                    OnPropertyChanged(nameof(TotalPrice));
                }
            }
        }
        // Make this a calculated property so it's always accurate
        public decimal TotalPrice => Price * Quantity;

    }
}
