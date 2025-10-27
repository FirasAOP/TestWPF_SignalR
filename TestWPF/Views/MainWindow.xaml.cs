using Microsoft.Extensions.DependencyInjection;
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
using System.Windows.Shapes;
using TestWPF.ViewModels;

namespace TestWPF.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly MainViewModel _vm;

        public MainWindow(IServiceProvider serviceProvider, MainViewModel vm )
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            _vm = vm;
            _vm.MainFrame = MainFrame;
            DataContext = _vm;
            // Load your default page
            MainFrame.Navigate(_serviceProvider.GetRequiredService<StaticPage>());
        }

        private void StaticPage_Click(object sender, RoutedEventArgs e)
        {
            var page = _serviceProvider.GetRequiredService<StaticPage>();
            _vm.NavigateTo(page);
        }

        private void AlbumsPage_Click(object sender, RoutedEventArgs e)
        {
            var page = _serviceProvider.GetRequiredService<AlbumsPage>();
            _vm.NavigateTo(page);
        }
    }
}
