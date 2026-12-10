using System.Windows;
using System.Windows.Input;

namespace Conditory
{
    public partial class NewPasswordWindow : Window
    {
        public NewPasswordWindow()
        {
            InitializeComponent();
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            if (PasswordBox.Password != ConfirmPasswordBox.Password)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (PasswordBox.Password.Length < 3)
            {
                MessageBox.Show("Пароль должен быть не короче 3 символов", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBox.Show("Пароль успешно изменен!\nТеперь вы можете войти в систему.",
                            "Успех",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void BackButton_Click(object sender, MouseButtonEventArgs e)
        {
            VerificationCodeWindow verificationWindow = new VerificationCodeWindow();
            verificationWindow.Show();
            this.Close();
        }
    }
}