using System;
using System.Collections.Generic;
using System.Windows;
using BusinessObjects;

namespace NguyenHuuNhatDuyWPF.Views.Dialogs
{
    public partial class AddEditRoomWindow : Window
    {
        public Room Room { get; private set; }
        private readonly List<RoomType> _types;

        // Constructor cho Add (thêm mới)
        public AddEditRoomWindow(List<RoomType> types)
        {
            InitializeComponent();
            _types = types;
            cboRoomType.ItemsSource = _types;
            Room = new Room();
        }

        // Constructor cho Edit (chỉnh sửa)
        public AddEditRoomWindow(List<RoomType> types, Room existing) : this(types)
        {
            if (existing == null) return;

            Room = new Room
            {
                RoomID = existing.RoomID,
                RoomNumber = existing.RoomNumber,
                RoomDescription = existing.RoomDescription,
                RoomMaxCapacity = existing.RoomMaxCapacity,
                RoomPricePerDate = existing.RoomPricePerDate,
                RoomTypeID = existing.RoomTypeID,
                RoomType = existing.RoomType,
                RoomStatus = existing.RoomStatus
            };

            txtNumber.Text = Room.RoomNumber;
            txtDesc.Text = Room.RoomDescription;
            txtCapacity.Text = Room.RoomMaxCapacity.ToString();
            txtPrice.Text = Room.RoomPricePerDate.ToString();
            cboRoomType.SelectedValue = Room.RoomTypeID;
        }

        // Nút Save
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNumber.Text))
            {
                MessageBox.Show("Room number is required.");
                return;
            }

            if (!int.TryParse(txtCapacity.Text, out int capacity) || capacity <= 0)
            {
                MessageBox.Show("Capacity must be a positive integer.");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Price must be a non-negative decimal.");
                return;
            }

            if (cboRoomType.SelectedItem is not RoomType selectedType)
            {
                MessageBox.Show("Please select a room type.");
                return;
            }

            Room.RoomNumber = txtNumber.Text.Trim();
            Room.RoomDescription = txtDesc.Text.Trim();
            Room.RoomMaxCapacity = capacity;
            Room.RoomPricePerDate = price;
            Room.RoomTypeID = selectedType.RoomTypeID;
            Room.RoomType = selectedType;
            Room.RoomStatus = 1;

            DialogResult = true;
        }

        // Nút Cancel
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}


