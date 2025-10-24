using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

using BusinessObjects;
using Services;
using NguyenHuuNhatDuyWPF.Views.Dialogs;

namespace NguyenHuuNhatDuyWPF.Views
{
    public partial class AdminWindow : Window
    {
        private readonly ICustomerService _customerService;
        private readonly IRoomService _roomService;
        private readonly IRoomTypeService _roomTypeService;
        private readonly IBookingService _bookingService;

        private List<Customer> _customers = new();
        private List<Room> _rooms = new();

        public AdminWindow()
        {
            InitializeComponent();
            _customerService = new CustomerService();
            _roomService = new RoomService();
            _roomTypeService = new RoomTypeService();
            _bookingService = new BookingService();

            dpStart.SelectedDate = DateTime.Today.AddMonths(-1);
            dpEnd.SelectedDate = DateTime.Today;

            LoadCustomers();
            LoadRooms();
        }

        #region Customers
        private void LoadCustomers()
        {
            _customers = _customerService.GetCustomers();
            dgCustomers.ItemsSource = _customers;
        }

        private void BtnSearchCust_Click(object sender, RoutedEventArgs e)
        {
            var key = txtSearchCust.Text.Trim();
            _customers = _customerService.GetCustomers(key);
            dgCustomers.ItemsSource = _customers;
        }

        private void BtnReloadCust_Click(object sender, RoutedEventArgs e) => LoadCustomers();

        private void BtnAddCust_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Dialogs.AddEditCustomerWindow();
            if (dlg.ShowDialog() == true)
            {
                var list = _customerService.GetCustomers();
                int newId = list.Any() ? list.Max(x => x.CustomerID) + 1 : 1;
                dlg.Customer.CustomerID = newId;
                _customerService.Add(dlg.Customer);
                LoadCustomers();
            }
        }

        private void BtnEditCust_Click(object sender, RoutedEventArgs e)
        {
            if (dgCustomers.SelectedItem is Customer sel)
            {
                var dlg = new Dialogs.AddEditCustomerWindow(sel);
                if (dlg.ShowDialog() == true)
                {
                    _customerService.Update(dlg.Customer);
                    LoadCustomers();
                }
            }
            else MessageBox.Show("Please select a customer.");
        }

        private void BtnDeleteCust_Click(object sender, RoutedEventArgs e)
        {
            if (dgCustomers.SelectedItem is Customer sel)
            {
                if (MessageBox.Show("Delete this customer?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    _customerService.Delete(sel.CustomerID);
                    LoadCustomers();
                }
            }
        }
        #endregion

        #region Rooms
        private void LoadRooms()
        {
            _rooms = _roomService.GetRooms();
            foreach (var r in _rooms)
                r.RoomType = _roomTypeService.GetRoomTypes().FirstOrDefault(t => t.RoomTypeID == r.RoomTypeID);
            dgRooms.ItemsSource = _rooms;
        }

        private void BtnSearchRoom_Click(object sender, RoutedEventArgs e)
        {
            var key = txtSearchRoom.Text.Trim();
            _rooms = _roomService.GetRooms(key);
            foreach (var r in _rooms)
                r.RoomType = _roomTypeService.GetRoomTypes().FirstOrDefault(t => t.RoomTypeID == r.RoomTypeID);
            dgRooms.ItemsSource = _rooms;
        }

        private void BtnReloadRoom_Click(object sender, RoutedEventArgs e) => LoadRooms();

        private void BtnAddRoom_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Dialogs.AddEditRoomWindow(_roomTypeService.GetRoomTypes());
            if (dlg.ShowDialog() == true)
            {
                var list = _roomService.GetRooms();
                int newId = list.Any() ? list.Max(x => x.RoomID) + 1 : 1;
                dlg.Room.RoomID = newId;
                _roomService.Add(dlg.Room);
                LoadRooms();
            }
        }

        private void BtnEditRoom_Click(object sender, RoutedEventArgs e)
        {
            if (dgRooms.SelectedItem is Room sel)
            {
                var dlg = new Dialogs.AddEditRoomWindow(_roomTypeService.GetRoomTypes(), sel);
                if (dlg.ShowDialog() == true)
                {
                    _roomService.Update(dlg.Room);
                    LoadRooms();
                }
            }
            else MessageBox.Show("Please select a room.");
        }

        private void BtnDeleteRoom_Click(object sender, RoutedEventArgs e)
        {
            if (dgRooms.SelectedItem is Room sel)
            {
                if (MessageBox.Show("Delete this room?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    _roomService.Delete(sel.RoomID);
                    LoadRooms();
                }
            }
        }
        #endregion

        #region Reports
        private class ReportRow
        {
            public int RoomID { get; set; }
            public string RoomNumber { get; set; } = string.Empty;
            public int BookingCount { get; set; }
            public decimal TotalRevenue { get; set; }
        }

        private void BtnGenerateReport_Click(object sender, RoutedEventArgs e)
        {
            DateTime start = dpStart.SelectedDate ?? DateTime.Today;
            DateTime end = dpEnd.SelectedDate ?? DateTime.Today;
            if (end < start)
            {
                MessageBox.Show("End date must be after start date.");
                return;
            }

            var bookings = _bookingService.GetBookingsBetween(start, end);
            var rooms = _roomService.GetRooms();

            var rows = rooms.Select(r =>
            {
                var related = bookings.Where(b => b.RoomID == r.RoomID);
                return new ReportRow
                {
                    RoomID = r.RoomID,
                    RoomNumber = r.RoomNumber,
                    BookingCount = related.Count(),
                    TotalRevenue = related.Sum(x => x.TotalAmount)
                };
            }).OrderByDescending(x => x.TotalRevenue).ToList();

            dgReport.ItemsSource = rows;
        }
        #endregion
    }
}

