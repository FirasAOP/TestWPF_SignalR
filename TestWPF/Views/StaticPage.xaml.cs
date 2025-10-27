using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TestWPF.ViewModels;

namespace TestWPF.Views
{
    /// <summary>
    /// Interaction logic for StaticPage.xaml
    /// </summary>
    public partial class StaticPage : Page
    {
        private readonly StaticPageViewModel _vm;
        public StaticPage(StaticPageViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            DataContext = vm;
        }
        private async void Connect_Click(object sender, RoutedEventArgs e)
        {
            await _vm.ConnectToHub();
        }

        private async void SendTest_Click(object sender, RoutedEventArgs e)
        {
            await _vm.SendTestingMessage();
        }
    }
}
