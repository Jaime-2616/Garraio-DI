using System.Windows;
using Ariketa1.ViewModels;

namespace Ariketa1.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = new MainViewModel();
        }
    }
}