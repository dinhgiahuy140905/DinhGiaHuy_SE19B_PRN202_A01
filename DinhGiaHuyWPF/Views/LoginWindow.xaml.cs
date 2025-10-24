using System.Linq;
using System.Windows;
using Microsoft.Extensions.Configuration;
using System.IO;
using BusinessObjects;
using Services;

namespace NguyenHuuNhatDuyWPF.Views
{
    public partial class LoginWindow : Window
    {
        private readonly ICustomerService _customerService;
        private readonly IConfiguration _config;

        public LoginWindow()
        {
            InitializeComponent();

            _customerService = new CustomerService();

            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
            var builder = new ConfigurationBuilder()
                .AddJsonFile(path, optional: true, reloadOnChange: true);
            _config = builder.Build();

        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password.Trim();

            string adminEmail = _config["AdminAccount:Email"];
            string adminPassword = _config["AdminAccount:Password"];
            MessageBox.Show($"Admin = {adminEmail} / {adminPassword}");

            // 🧑‍💼 Login as Admin
            if (email == adminEmail && password == adminPassword)
            {
                new AdminWindow().Show();
                this.Close();
                return;
            }
            // Debug xem đọc được bao nhiêu customer
            var all = _customerService.GetCustomers();
            MessageBox.Show($"Loaded {all.Count} customers");

            // 👤 Login as Customer
            
            var customers = _customerService.GetCustomers();

            // Chuẩn hóa dữ liệu nhập vào (tránh lỗi do khoảng trắng, chữ hoa)
            email = email.Trim().ToLower();
            password = password.Trim();

            var customer = customers.FirstOrDefault(c =>
                c.EmailAddress.Trim().ToLower() == email &&
                c.Password.Trim() == password);

            if (customer != null)
            {
                MessageBox.Show($"Welcome {customer.CustomerFullName}!");
                new CustomerWindow(customer).Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid email or password!", "Login Failed",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
    }
}

