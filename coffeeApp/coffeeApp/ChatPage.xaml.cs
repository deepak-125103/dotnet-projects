using coffeeApp.Models;
using System.Collections.ObjectModel;


namespace coffeeApp;

public partial class ChatPage : ContentPage
{
	public ObservableCollection<ChatMessage> Messages { get; set; }
	public ChatPage()
	{
        InitializeComponent();

		Messages = new ObservableCollection<ChatMessage>()
		{
			new ChatMessage{ Text = "Hello!", IsIncoming = true},
			new ChatMessage{ Text = "Hi, How are you?", IsIncoming = false},
			new ChatMessage{ Text = "I'm good!", IsIncoming = true},
			new ChatMessage{ Text = "Let's build a MAUI app", IsIncoming = false},
			new ChatMessage{ Text = "I miss you Baby...", IsIncoming = true},
		};
		BindingContext = this;
	}

    
}