using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestWPF.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TestWPF.Services;
using TestWPF.ViewModels;

namespace TestWPF
{
    public class Program
    {
        [STAThread]
        public static void Main()
        {
            var host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // Register services
                    services.AddSingleton<ApiService>();
                    services.AddSingleton<SignalRService>();
                    // Register ViewModels
                    services.AddSingleton<MainViewModel>();
                    services.AddTransient<StaticPageViewModel>();
                    services.AddTransient<AlbumsPageViewModel>();

                    // Register Views
                    services.AddSingleton<MainWindow>();
                    services.AddTransient<StaticPage>();
                    services.AddTransient<AlbumsPage>();
                })
                .Build();

            var app = new App();
           // app.InitializeComponent();

            // Run with DI-created MainWindow
            var mainWindow = host.Services.GetRequiredService<MainWindow>();
            app.Run(mainWindow);
        }
    }
}
