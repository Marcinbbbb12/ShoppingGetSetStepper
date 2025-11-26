using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Shoppingi;

public partial class MainPage : ContentPage
{
   

    public class ShoppingItem : INotifyPropertyChanged
    {
        decimal price;
        int quantity;

        public string Name { get; set; }
        public decimal Price
        {
            get => price;
            set { price = value; OnPropertyChanged(nameof(Price)); OnPropertyChanged(nameof(TotalPrice)); }
        }
        public int Quantity
        {
            get => quantity;
            set { quantity = value; OnPropertyChanged(nameof(Quantity)); OnPropertyChanged(nameof(TotalPrice)); }
        }

        public decimal TotalPrice => Price * Quantity;

        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged(string n) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }

    public class ShoppingListViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<ShoppingItem> Items { get; } = new();
        public decimal TotalSum => Items.Sum(x => x.TotalPrice);

        public ShoppingListViewModel()
        {
            Items.CollectionChanged += (_, e) =>
            {
                if (e.NewItems != null)
                    foreach (ShoppingItem item in e.NewItems)
                        item.PropertyChanged += ItemChanged;

                if (e.OldItems != null)
                    foreach (ShoppingItem item in e.OldItems)
                        item.PropertyChanged -= ItemChanged;

                OnPropertyChanged(nameof(TotalSum));
            };
        }

        void ItemChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ShoppingItem.TotalPrice))
                OnPropertyChanged(nameof(TotalSum));
        }

        public void AddItem(string name, decimal price, int qty)
        {
            Items.Add(new ShoppingItem { Name = name, Price = price, Quantity = qty });
            OnPropertyChanged(nameof(TotalSum));
        }

        public void RemoveItem(ShoppingItem item)
        {
            Items.Remove(item);
            OnPropertyChanged(nameof(TotalSum));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged(string n) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }

 

    ShoppingListViewModel vm = new();

    public MainPage()
    {
        InitializeComponent();
        BindingContext = vm;
    }

    void OnAddClicked(object sender, EventArgs e)
    {
        if (decimal.TryParse(CenaEntry.Text, out decimal cena))
        {
            vm.AddItem(NazwaEntry.Text, cena, (int)IloscStepper.Value);

            NazwaEntry.Text = "";
            CenaEntry.Text = "";
            IloscStepper.Value = 1;
        }
    }

    void OnRemoveClicked(object sender, EventArgs e)
    {
        var item = (sender as Button)?.BindingContext as ShoppingItem;
        vm.RemoveItem(item);
    }
}
