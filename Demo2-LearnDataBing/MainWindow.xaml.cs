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

namespace Demo2_LearnDataBing
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public UserInfo CurrentUser { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            // 1. 初始化数据
            CurrentUser = new UserInfo { Name = "张三", Position = "高级.NET工程师", Level = 5 };
            
            // 2. 绑定上下文：这是 View 寻找数据的根基
            this.DataContext = CurrentUser;
        }
    }
}