using Microsoft.Extensions.Logging;
using Velvet_Brew.Pages;
using Velvet_Brew.Services;
using Velvet_Brew.ViewModels;





#if ANDROID
using Android.Graphics.Drawables;
using Android.Content.Res;
#endif

namespace Velvet_Brew
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // 1. Register Services(Singletons)
            // These hold our data globally

            builder.Services.AddSingleton<ProductServices>();
            builder.Services.AddSingleton<FavouriteService>();
            builder.Services.AddSingleton<ICartService, CartService>();  // The New Cart Service\


            //2. Register ViewMoles (Transients)
            // Created fresh when we navigate to the page
            builder.Services.AddTransient<HomeViewModel>();
            builder.Services.AddTransient<FavouriteViewModel>();
            builder.Services.AddTransient<ProfileViewModel>();
            builder.Services.AddTransient<CartViewModel>();
            builder.Services.AddTransient<ProductDetailsViewModel>();
            

            //3. Register Pages
            builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<FavouritePage>();
            builder.Services.AddTransient<ProfilePage>();
            builder.Services.AddTransient<CartPage>();
            builder.Services.AddTransient<ProductDetailsPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}