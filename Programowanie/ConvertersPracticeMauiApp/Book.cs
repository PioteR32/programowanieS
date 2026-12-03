namespace ConvertersPracticeMauiApp
{
    // Zadanie 9 – książka z tytułem i informacją o dostępności.
    public class Book : BindableObject
    {
        private string _title = string.Empty;
        private bool _isAvailable;

        public Book(string title, bool isAvailable)
        {
            Title = title;
            IsAvailable = isAvailable;
        }

        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged();
            }
        }

        public bool IsAvailable
        {
            get => _isAvailable;
            set
            {
                _isAvailable = value;
                OnPropertyChanged();
            }
        }
    }
}
