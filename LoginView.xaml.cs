using System.Windows;
using System.Windows.Controls;


namespace lab_14_ISp_231
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var passwordentered = PasswordBox.Password;
            string? envPw = "pass123";
            switch (envPw)
            {
                case null:
                    MessageBox.Show("Перемнная среды не найдена"); break;
                case var pw when pw == passwordentered && NextBoxName.Text == "student":
                    MessageBox.Show("Добро пожаловать!"); break;
                default:
                    MessageBox.Show("неверные данные"); break;
            }

        }
    }
}
