using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestWPF.Models;
using TestWPF.Services;

namespace TestWPF.ViewModels
{
    public class AlbumsPageViewModel
    {
        private readonly ApiService _apiService;
        public ObservableCollection<Album> Albums { get; set; } = new();

        public AlbumsPageViewModel(ApiService apiService)
        {
            _apiService = apiService;
            _ = LoadAlbumsAsync();
        }

        private async Task LoadAlbumsAsync()
        {
            var albums = await _apiService.GetAlbumsAsync();
            foreach (var album in albums)
                Albums.Add(album);
        }
    }
}
