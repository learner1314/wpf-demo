using Demo5_LearnHandyControl.Model;

namespace Demo5_LearnHandyControl
{
    public partial class MainWindow : HandyControl.Controls.Window
    {
        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}