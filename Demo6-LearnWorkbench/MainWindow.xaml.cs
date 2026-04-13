using Demo6_LearnWorkbench.Model;
using System.Windows;

namespace Demo6_LearnWorkbench
{
    public partial class MainWindow : Window
    {
        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
