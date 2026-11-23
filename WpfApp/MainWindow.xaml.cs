using System.Text;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            if (!TryParseDouble(TextBoxX.Text, out double x))
            {
                MessageBox.Show("Некоректне значення параметра x!", "Помилка вводу", 
                                MessageBoxButton.OK, MessageBoxImage.Error);
                TextBoxX.Focus();
                return;
            }
            if (!TryParseDouble(TextBoxY.Text, out double y))
            {
                MessageBox.Show("Некоректне значення параметра y!", "Помилка вводу", 
                                MessageBoxButton.OK, MessageBoxImage.Error);
                TextBoxY.Focus();
                return;
            }
            if (!TryParseDouble(TextBoxZ.Text, out double z))
            {
                MessageBox.Show("Некоректне значення параметра z!", "Помилка вводу", 
                                MessageBoxButton.OK, MessageBoxImage.Error);
                TextBoxZ.Focus();
                return;
            }
            double denominator = Math.Pow(x, 2) + Math.Pow(z, 3) + 4;

            if (Math.Abs(denominator) < 1e-12)
            {
                MessageBox.Show("Знаменник дорівнює нулю! Ділення на нуль неможливе.", "Помилка обчислення", 
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            double underRoot = 3 + Math.Tan(x) - (y / 2.0);
            double numerator = Math.Cbrt(underRoot);

            // result
            double result = numerator / denominator;

            // Check tg(x) is not infinity 
            if (double.IsNaN(result) || double.IsInfinity(result))
            {
                MessageBox.Show("Неможливо обчислити вираз для заданих значень (порушення ОДЗ).", "Помилка обчислення", 
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show($"Результат обчислення: result = {result:F4}", "Результат", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private bool TryParseDouble(string input, out double value)
        {
   
            string normalized = input.Replace(',', '.');
            return double.TryParse(normalized, out value);
        }
}