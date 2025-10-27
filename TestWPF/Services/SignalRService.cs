using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestWPF.Services
{
    public class SignalRService
    {
       private HubConnection _connection;

        public event Action<string>? SantyCheckReceived;
        public event Action<string>? JoinedGroupReceived;
        public event Action<string>? WifiConnectionStatusChanged;
        public event Action<string>? SystemConnectionStatusChanged;

        public async Task ConnectAsync(string hubUrl)
        {
            //_connection = new HubConnectionBuilder()
            //    .WithUrl(hubUrl)
            //    .WithAutomaticReconnect()
            //    .Build();
            // Build connection with custom header and automatic reconnect
            _connection = new HubConnectionBuilder()
                .WithUrl(hubUrl, options =>
                {
                    options.Headers.Add("HG_Header", "HG_AlphaOmega_1993");
                })
                .WithAutomaticReconnect(new[] { TimeSpan.Zero, TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(10) })
                .Build();

            // Handle server → client events
            _connection.On<string>("SantyCheck", msg => SantyCheckReceived?.Invoke(msg));
            _connection.On<object>("JoinedGroup", data => JoinedGroupReceived?.Invoke(data.ToString() ?? ""));
            _connection.On<object>("WifiConnection", data => WifiConnectionStatusChanged?.Invoke(data.ToString() ?? ""));
            _connection.On<object>("SystemConnection", data => SystemConnectionStatusChanged?.Invoke(data.ToString() ?? ""));

            await _connection.StartAsync();
            Console.WriteLine("✅ Connected to hub");
        }

        public async Task JoinGroupAsync(string groupName)
        {
            if (_connection?.State == HubConnectionState.Connected)
                await _connection.InvokeAsync("JoinGroup", groupName);
        }

        public async Task ConnectionStartedAsync(string message)
        {
            if (_connection?.State == HubConnectionState.Connected)
                await _connection.InvokeAsync("connectionStarted", message);
        }

        public async Task SendTestingMessageAsync(string message)
        {
            if (_connection?.State == HubConnectionState.Connected)
                await _connection.InvokeAsync("Testing", message);
        }
    }
}
