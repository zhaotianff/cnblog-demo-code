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

namespace PanelSwitcherDemo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Prev_Click(object sender, RoutedEventArgs e)
        {
            this.Switcher.Prev();
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            this.Switcher.Next();
        }

        private void Select_Click(object sender, RoutedEventArgs e)
        {
            this.Switcher.SelectedIndex = 2;
        }
    }
}