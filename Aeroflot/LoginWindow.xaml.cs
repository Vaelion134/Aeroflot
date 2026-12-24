using System.Windows;

namespace Aeroflot
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            LoginBox.Focus();
        }

        private void Enter_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string pass = PassBox.Password;
            Window next = null;

            if (login == "admin" && pass == "777") next = new AdminWindow();
            if (login == "kass" && pass == "888") next = new CashierWindow();
            if (login == "disp" && pass == "999") next = new DispatcherWindow();

            if (next == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }
            next.Show();
            Close();
        }
    }
}
