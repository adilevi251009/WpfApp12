using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using CarApp;

namespace WpfApp12
{
    public partial class MainWindow : Window
    {
        private List<Car> cars = new();

        public MainWindow()
        {
            InitializeComponent();
            LoadCars();
        }

        private void LoadCars()
        {
            cars = new List<Car>
            {
                new Car("Mazda 3", 2021, "Red", 115000, false, 5, 1),
                new Car("BMW M3", 2023, "Black", 420000, true, 4, 1),
                new Car("Kia Picanto", 2019, "White", 65000, false, 4, 2),
                new Car("Ferrari 488", 2022, "Red", 950000, true, 2, 1),
                new Car("Toyota Corolla", 2020, "Gray", 110000, false, 5, 2),
                new Car("Porsche 911", 2021, "Yellow", 870000, true, 2, 1),
                new Car("Tesla Model 3", 2024, "Blue", 220000, false, 5, 1),
                new Car("Audi R8", 2018, "Red", 700000, true, 2, 3),
                new Car("Hyundai Tucson", 2022, "Black", 180000, false, 7, 2),
                new Car("Honda Civic", 2021, "Silver", 125000, false, 5, 1)
            };

            CarListView.ItemsSource = cars;
            CarGrid.ItemsSource = cars;
        }

        private void CarListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CarListView.SelectedItem is Car car)
            {
                CarDetails.Text = $"Model: {car.Model}\nYear: {car.Year}\nColor: {car.Color}\n" +
                                  $"Price: {car.Price:N0} ₪\n" +
                                  $"Sports car? {(car.IsSport ? "Yes" : "No")}\n" +
                                  $"Seats: {car.Seats}\nHead: {car.Hand}";
            }
        }

        private void CarGrid_RightClick(object sender, MouseButtonEventArgs e)
        {
            if (CarGrid.SelectedItem is Car selectedCar)
            {
                ContextMenu menu = new ContextMenu();

                MenuItem deleteItem = new MenuItem { Header = "מחיקת רכב" };
                deleteItem.Click += (s, ev) =>
                {
                    cars.Remove(selectedCar);
                    RefreshList();
                };

                MenuItem editItem = new MenuItem { Header = "עדכן מחיר (+1000 ₪)" };
                editItem.Click += (s, ev) =>
                {
                    selectedCar.Price += 1000;
                    RefreshList();
                };

                menu.Items.Add(deleteItem);
                menu.Items.Add(editItem);
                menu.IsOpen = true;
            }
        }

        private void RefreshList()
        {
            CarListView.ItemsSource = null;
            CarGrid.ItemsSource = null;
            CarListView.ItemsSource = cars;
            CarGrid.ItemsSource = cars;
        }
    }
}


namespace CarApp
{
    public class Car
    {
        private string _model;
        private int _year;
        private string _color;
        private double _price;
        private bool _isSport;
        private int _seats;
        private int _hand;

        public string Model { get => _model; set => _model = value; }
        public int Year { get => _year; set => _year = value; }
        public string Color { get => _color; set => _color = value; }
        public double Price { get => _price; set => _price = value; }
        public bool IsSport { get => _isSport; set => _isSport = value; }
        public int Seats { get => _seats; set => _seats = value; }
        public int Hand { get => _hand; set => _hand = value; }

        public Car(string model, int year, string color, double price, bool isSport, int seats, int hand)
        {
            Model = model;
            Year = year;
            Color = color;
            Price = price;
            IsSport = isSport;
            Seats = seats;
            Hand = hand;
        }

        public override string ToString()
        {
            return $"{Model} ({Year})";
        }
    }
}