using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ugromadar
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.Focusable = true;
            this.Focus();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            // Check if Space key is pressed
            if (e.Key == Key.Space)
            {
                e.Handled = true;


                double fel = Canvas.GetTop(bee);
                fel -= 15;
                Canvas.SetTop(bee, fel);
                double velocity = 0;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}