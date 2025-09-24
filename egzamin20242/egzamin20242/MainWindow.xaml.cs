using System.IO;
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

namespace egzamin20242
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Entry[] nentry;
        int current_idx = 0;

        public MainWindow()
        {
            InitializeComponent();

            string data = File.ReadAllText(@"../../../resources/Data.txt");

            List<Entry> entries = new List<Entry>();

            foreach (string line in data.Split("\n\r\n"))
            {
                string[] sentry = line.Split("\n");
                Entry e = new(sentry[0], sentry[1], sentry[2], sentry[3], int.Parse(sentry[4]));

                entries.Add(e);
            }

            this.nentry = entries.ToArray();


            setFields();
            Prev.Click += PrevClick;
            Next.Click += NextClick;

            Pobierz.Click += (object sender, RoutedEventArgs e) =>
            {
                nentry[current_idx].downloadNumber += 1;
                Downloads.Content = nentry[current_idx].downloadNumber;
            };
        }
        public class Entry(string artist, string album, string songsNumber, string year, int downloadNumber)
        {
            public string artist = artist;
            public string album = album;
            public string songsNumber = songsNumber;
            public string year = year;
            public int downloadNumber = downloadNumber;
        }
        private void PrevClick(object sender, RoutedEventArgs e)
        {
            current_idx--;
            if (current_idx < 0) {
                current_idx = nentry.Length - 1;
            }
            setFields();
        }

        private void NextClick(object sender, RoutedEventArgs e) {
            current_idx++;
            if (current_idx == nentry.Length) {
                current_idx = 0;
            }
            setFields();
        }
        private void setFields()
        {
            Creator.Content = nentry[current_idx].artist;
            Album.Content = nentry[current_idx].album;
            Year.Content = nentry[current_idx].year;
            Count.Content = new TextBlock() { Text = nentry[current_idx].songsNumber + " utworów", TextWrapping = TextWrapping.NoWrap };
            Downloads.Content = nentry[current_idx].downloadNumber;
        }

    }
}