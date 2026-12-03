using System.Collections.ObjectModel;

namespace ConvertersPracticeMauiApp
{
    public class MainPageViewModel : BindableObject
    {
        // Zadanie 1 – Pakowanie przesyłek (plan: 20 przesyłek, początkowo 0)
        private int _packagesCount = 0;

        public int PackagesCount
        {
            get => _packagesCount;
            set
            {
                _packagesCount = value;
                OnPropertyChanged();
            }
        }

        // Zadanie 2 – Formularz zgłoszenia usterki
        private string _faultDescription = string.Empty;

        public string FaultDescription
        {
            get => _faultDescription;
            set
            {
                _faultDescription = value;
                OnPropertyChanged();
            }
        }

        // Zadanie 3 – Wybór adresu dostawy (początkowo zaznaczony CheckBox)
        private bool _useSavedAddress = true;

        public bool UseSavedAddress
        {
            get => _useSavedAddress;
            set
            {
                _useSavedAddress = value;
                OnPropertyChanged();
            }
        }

        private string _customAddress = string.Empty;

        public string CustomAddress
        {
            get => _customAddress;
            set
            {
                _customAddress = value;
                OnPropertyChanged();
            }
        }

        public string SavedAddress => "ul. Przykładowa 12, 00-950 Warszawa";

        // Zadanie 4 – Dostosowanie wielkości tekstu (początkowo 100%)
        private double _zoomPercent = 100;

        public double ZoomPercent
        {
            get => _zoomPercent;
            set
            {
                _zoomPercent = value;
                OnPropertyChanged();
            }
        }

        // Zadanie 7 – Priorytet zgłoszenia (początkowo „Zwykły”)
        public List<string> Priorities { get; } = new()
        {
            "Zwykły",
            "Ważny",
            "Pilny"
        };

        private string _selectedPriority = "Zwykły";

        public string SelectedPriority
        {
            get => _selectedPriority;
            set
            {
                _selectedPriority = value;
                OnPropertyChanged();
            }
        }

        // Zadanie 9 – Dostępność książek w bibliotece (oba stany na liście)
        public ObservableCollection<Book> Books { get; } = new()
        {
            new Book("Czarne czarne", true),
            new Book("Krzak. Trylogia o krzaku", false),
            new Book("Solaris", true)
        };
    }
}
