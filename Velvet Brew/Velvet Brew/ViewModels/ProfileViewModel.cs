using System.Windows.Input;
using Velvet_Brew.Models;
public class ProfileViewModel : BaseViewModel
{
    public UserModel User { get; set; }

    public ICommand EditNameCommand { get; }
    public ICommand EditPhoneCommand { get; }
    public ICommand EditAddressCommand { get; }
    public ICommand LogoutCommand { get; }
    public ProfileViewModel()
    {
        User = new UserModel
        {
            Username = "Deepak",
            Phone = "1234567890",
            Address = "123 Main St, Sirsa",
            ProfileImage = "profileimage.jpg"
        };

        EditNameCommand = new Command(OnEditName);
        EditPhoneCommand = new Command(OnEditPhone);
        EditAddressCommand = new Command(OnEditAddress);
        LogoutCommand = new Command(OnLogout);
    }

    void OnEditName()
    {
        // Logic to edit name
    }

    void OnEditPhone()
    {
        // Logic to edit phone
    }

    void OnEditAddress()
    {
        // Logic to edit address
    }

    void OnLogout()
    {
        // Logic to logout
    }
}

