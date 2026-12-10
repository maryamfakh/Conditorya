using System.Windows;
using System.Windows.Input;

namespace Conditory
{
    public partial class VerificationCodeWindow : Window
    {
        public VerificationCodeWindow()
        {
            InitializeComponent();
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CodeBox.Text))
            {
                MessageBox.Show("Введите код из письма", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NewPasswordWindow newPasswordWindow = new NewPasswordWindow();
            newPasswordWindow.Show();
            this.Close();
        }

        private void BackButton_Click(object sender, MouseButtonEventArgs e)
        {
            PasswordResetWindow resetWindow = new PasswordResetWindow();
            resetWindow.Show();
            this.Close();
        }
    }
}