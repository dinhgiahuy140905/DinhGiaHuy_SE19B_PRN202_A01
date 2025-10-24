using System.Windows;
using BusinessObjects;

namespace NguyenHuuNhatDuyWPF.Views.Dialogs
{
    public partial class AddEditCustomerWindow : Window
    {
        public Customer Customer { get; private set; }

        public AddEditCustomerWindow()
        {
            InitializeComponent();
            Customer = new Customer();
        }

        public AddEditCustomerWindow(Customer existing) : this()
        {
            if (existing == null) return;

            Customer = new Customer
            {
                CustomerID = existing.CustomerID,
                CustomerFullName = existing.CustomerFullName,
                EmailAddress = existing.EmailAddress,
                Password = existing.Password,
                Telephone = existing.Telephone
            };

            txtName.Text = Customer.CustomerFullName;
            txtEmail.Text = Customer.EmailAddress;
            txtPassword.Password = Customer.Password;
            txtPhone.Text = Customer.Telephone;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                MessageBox.Show("Email and password are required.");
                return;
            }

            Customer.CustomerFullName = txtName.Text.Trim();
            Customer.EmailAddress = txtEmail.Text.Trim();
            Customer.Password = txtPassword.Password.Trim();
            Customer.Telephone = txtPhone.Text.Trim();

            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}

