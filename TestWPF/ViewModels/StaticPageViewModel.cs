using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using TestWPF.Services;

namespace TestWPF.ViewModels
{
    public class StaticPageViewModel : INotifyPropertyChanged
    {
        public string Message => "Welcome to the Static Page!";
        private readonly SignalRService _signalRService;
        private string _receivedMessage;
        private string _status;
        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }
        public StaticPageViewModel(SignalRService signalRService)
        {
            _signalRService = signalRService;
            // Subscribe to events
            _signalRService.SantyCheckReceived += msg => Status = $"SantyCheck: {msg}";
            _signalRService.JoinedGroupReceived += data => Status = $"Joined Group: {data}";
            _signalRService.WifiConnectionStatusChanged += data => Status = $"Wi-Fi Status: {data}";
            _signalRService.SystemConnectionStatusChanged += data => Status = $"System Status: {data}";
        }
       

        public async Task ConnectToHub()
        {
            await _signalRService.ConnectAsync("https://localhost:7018/hubs/HG_websocket");
            await _signalRService.JoinGroupAsync("HG");
            await _signalRService.ConnectionStartedAsync("Init");
        }

        public async Task SendTestingMessage()
        {
            await _signalRService.SendTestingMessageAsync("Hello from WPF client");
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
