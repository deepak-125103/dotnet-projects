
using Velvet_Brew.Pages;

namespace Velvet_Brew
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
           

        }
    }
}