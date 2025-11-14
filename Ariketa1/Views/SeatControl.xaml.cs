using System.Windows.Controls;
using Ariketa1.ViewModels;

namespace Ariketa1.Views
{
    public partial class SeatControl : UserControl
    {
        public SeatControl()
        {
            InitializeComponent();
        }

        public SeatControl(SeatViewModel viewModel) : this()
        {
            DataContext = viewModel;
        }
    }
}