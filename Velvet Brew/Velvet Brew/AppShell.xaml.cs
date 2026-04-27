using Velvet_Brew.Pages;
namespace Velvet_Brew
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            //Routing
            Routing.RegisterRoute(nameof(ProductDetailsPage), typeof(ProductDetailsPage));
            Routing.RegisterRoute(nameof(FavouritePage), typeof(FavouritePage));
            Routing.RegisterRoute(nameof(CartPage), typeof(CartPage));

            // Ensure ProfilePage route is registered so Shell can resolve it by name
            Routing.RegisterRoute(nameof(ProfilePage), typeof(ProfilePage));
        }
    }
}
