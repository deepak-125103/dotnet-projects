using System.ComponentModel;
using System.Runtime.CompilerServices;
namespace Velvet_Brew.Models
{
    public class FoodItem : IEquatable<FoodItem>
    {
        // Ensure Id is unique and stable so equality works across instances
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Rating { get; internal set; }
        public string Description { get; internal set; }

        private bool _isFavorite;
        public bool IsFavorite
        {
            get => _isFavorite;
            set
            {
                if (_isFavorite != value)
                {
                    _isFavorite = value;
                    OnPropertyChanged();

                    // Notify UI of change if using INotifyPropertyChanged
                }
            }
        }

        public bool Equals(FoodItem? other) => other is not null && Id == other.Id;
        public override bool Equals(object? obj) => Equals(obj as FoodItem);
        public override int GetHashCode() => Id?.GetHashCode() ?? 0;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}

