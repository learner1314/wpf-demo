using System.Windows;
using Demo4_LearnDependencyInjection.Model;

namespace Demo4_LearnDependencyInjection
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
