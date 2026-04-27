using System.Collections.ObjectModel;
using System.Text.Json;
using Velvet_Brew.Models;

namespace Velvet_Brew.Services
{
    public interface ICartService
    {
        ObservableCollection<CartItem> Orders { get; }
        decimal Total { get; }
        void Add(FoodItem product, int quantity = 1);

        void Remove(string peoductId);
        void UpdateQuantity(string productId, int amount);
        void Clear();
        
    }
    public class CartService : ICartService
    {
        public ObservableCollection<CartItem> Orders { get; } = new();
        public decimal Total => Orders.Sum(x => x.Price * x.Quantity);

        private const string CartKey = "User_cart";

        public CartService() => LoadFromStorage();

        public void Add(FoodItem product, int quantity = 1)
        {
            var existing = Orders.FirstOrDefault(x => x.ProductId == product.Id);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else 
            {
                Orders.Add(new CartItem
                { 
                    ProductId= product.Id,
                        Name = product.Name,
                        Price = product.Price,
                        Image = product.Image,
                        Quantity = quantity
                });
            }
            SaveToStorage();
        }

        public void UpdateQuantity(string productId, int amount)
        {
            var item = Orders.FirstOrDefault(x => x.ProductId == productId);
            if (item == null) return;
            
            item.Quantity += amount;
            if (item.Quantity <=0) Orders.Remove(item);

            SaveToStorage();
            
        }

        public void Remove(string productId)
        {
            var item = Orders.FirstOrDefault(x => x.ProductId == productId);
            if (item != null) Orders.Remove(item);

            SaveToStorage();
        }

        private void SaveToStorage()
        {
            // Implement saving Orders to local storage (e.g., Preferences, File, or Database)

            var json = JsonSerializer.Serialize(Orders);
            Preferences.Default.Set(CartKey, json);
        }

        private void LoadFromStorage()
        {
            // Implement loading Orders from local storage
            var json = Preferences.Default.Get(CartKey, string.Empty);
            if (string.IsNullOrEmpty(json)) return;
            
            var items = JsonSerializer.Deserialize<List<CartItem>>(json);
            foreach(var item in items)
                Orders.Add(item);
        }

        public void Clear()
        {
            throw new NotImplementedException();
        }
    }
}
