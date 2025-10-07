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

namespace egzamin202503
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Color to slider
            // ColorV to jego label

            Blue.ValueChanged += Blue_ValueChanged;
            Red.ValueChanged += Red_ValueChanged;
            Green.ValueChanged += Green_ValueChanged;

            Download.Click += Download_Click;
        }

        private void UpdateRect()
        {
            Color color = Color.FromRgb(
                byte.Parse(RedV.Content.ToString()!),
                byte.Parse(GreenV.Content.ToString()!),
                byte.Parse(BlueV.Content.ToString()!)
                );
            ColorRect.Fill = new SolidColorBrush(color);
        }

        private void Download_Click(object sender, RoutedEventArgs e)
        {
            Small.Content = $"{RedV.Content}, {BlueV.Content}, {GreenV.Content}";
            Color color = Color.FromRgb(
                byte.Parse(RedV.Content.ToString()!),
                byte.Parse(GreenV.Content.ToString()!),
                byte.Parse(BlueV.Content.ToString()!)
                );
            Small.Background = new SolidColorBrush(color);

        }

        private void Blue_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {

            BlueV.Content = (int)e.NewValue;
            UpdateRect();
        }
        private void Red_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {

            RedV.Content = (int)e.NewValue;
            UpdateRect();
        }
        private void Green_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {

            GreenV.Content = (int)e.NewValue;
            UpdateRect();
        }
    }
}