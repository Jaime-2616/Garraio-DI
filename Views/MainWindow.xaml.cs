using System.Windows;
using Ariketa1.ViewModels;

namespace Ariketa1.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Set the DataContext so XAML bindings (commands, Reservations collection) work
            DataContext = new MainViewModel();
        }
    }
}