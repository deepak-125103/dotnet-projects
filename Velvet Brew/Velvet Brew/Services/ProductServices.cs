using Velvet_Brew.Models;
using System.Collections.Generic;

namespace Velvet_Brew.Services
{
    public class ProductServices
    {
        public List<FoodItem> GetProducts() => new List<FoodItem>
            {
                new FoodItem
                {
                    Name = "Cappuccino",
                    Image = "cappuccino.jpg",
                    Price = 3,
                    Description = "A classic Italian coffee drink made with espresso and steamed milk, topped with a layer of frothy milk foam.",
                    Rating = "4.5"
                },
                new FoodItem
                {
                    Name = "Latte",
                    Image = "latte.jpg",
                    Price = 3,
                    Description = "A classic Italian coffee drink made with espresso and steamed milk, topped with a layer of frothy milk foam.",
                    Rating = "4.9"

                },
                new FoodItem
                {
                    Name = "Espresso",
                    Image = "espresso.jpg",
                    Price = 4,
                    Description = "A classic Italian coffee drink made with espresso and steamed milk, topped with a layer of frothy milk foam.",
                    Rating = "4.7"
                },

                new FoodItem
                {
                    Name = "Americano",
                    Image = "americano.jpg",
                    Price = 2,
                    Description = "A classic Italian coffee drink made with espresso and steamed milk, topped with a layer of frothy milk foam.",
                    Rating = "5.0"
                },
                new FoodItem
                {
                    Name = "Latte Macchiato",
                    Image = "latte_macchiato.jpg",
                    Price = 2,
                    Description = "A classic Italian coffee drink made with espresso and steamed milk, topped with a layer of frothy milk foam.",
                    Rating = "5.0"
                },
                new FoodItem
                {
                    Name = "Mocha",
                    Image = "mocha.jpg",
                    Price = 2,
                    Description = "A classic Italian coffee drink made with espresso and steamed milk, topped with a layer of frothy milk foam.",
                    Rating = "5.0"
                },
                new FoodItem
                {
                    Name = "Hot Chocolate",
                    Image = "hot_chocolate.jpg",
                    Price = 2,
                    Description = "A classic Italian coffee drink made with espresso and steamed milk, topped with a layer of frothy milk foam.",
                    Rating = "5.0"
                },
                 new FoodItem
                {
                    Name = "Frappe",
                    Image = "frappe.jpg",
                    Price = 2,
                    Description = "A classic Italian coffee drink made with espresso and steamed milk, topped with a layer of frothy milk foam.",
                    Rating = "5.0"
                },
            };
    }
}
