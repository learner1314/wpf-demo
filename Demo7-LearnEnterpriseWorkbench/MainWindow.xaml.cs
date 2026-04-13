using Demo7_LearnEnterpriseWorkbench.Models.ViewModels;
using System.Windows;

namespace Demo7_LearnEnterpriseWorkbench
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


