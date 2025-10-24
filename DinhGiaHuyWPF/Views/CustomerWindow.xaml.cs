using System.Linq;
using System.Windows;
using BusinessObjects;
using Services;

namespace NguyenHuuNhatDuyWPF.Views
{
    public partial class CustomerWindow : Window
    {
        private readonly Customer _customer;
        private readonly IRoomService _roomService;

        public CustomerWindow(Customer customer)
        {
            InitializeComponent();
            _customer = customer;
            _roomService = new RoomService();

            txtWelcome.Text = $"Welcome, {_customer.CustomerFullName}!";
        }

        private void BtnViewRooms_Click(object sender, RoutedEventArgs e)
        {
            var rooms = _roomService.GetRooms().Where(r => r.RoomStatus == 1).ToList();
            dgRooms.ItemsSource = rooms;
        }
    }
}

