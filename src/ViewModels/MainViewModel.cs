using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Threading.Tasks;
using Polly;
using System.Linq;

namespace courier.ViewModels
{
    public partial class Header : ObservableObject
    {
        [ObservableProperty]
        private string key = string.Empty;

        [ObservableProperty]
        private string value = string.Empty;
    }

    public partial class MainViewModel : ViewModelBase
    {
        [ObservableProperty]
        private string url = "https://api.example.com";

        [ObservableProperty]
        private string selectedMethod = "GET";

        public ObservableCollection<string> Methods { get; } = new ObservableCollection<string> { "GET", "POST", "PUT", "DELETE", "PATCH" };

        public ObservableCollection<Header> RequestHeaders { get; } = new ObservableCollection<Header>();

        [ObservableProperty]
        private string requestBody = string.Empty;

        public ObservableCollection<Header> ResponseHeaders { get; } = new ObservableCollection<Header>();

        [ObservableProperty]
        private string responseBody = string.Empty;

        [ObservableProperty]
        private string statusText = "Ready";

        [ObservableProperty]
        private bool isSuccessStatus;

        [ObservableProperty]
        private Header? selectedHeader;

        [RelayCommand]
        private void AddHeader()
        {
            RequestHeaders.Add(new Header { Key = "", Value = "" });
        }

        [RelayCommand]
        private void RemoveHeader(Header? header)
        {
            if (header != null)
            {
                RequestHeaders.Remove(header);
            }
        }

        [RelayCommand]
        private async Task Send()
        {
            ResponseHeaders.Clear();
            ResponseBody = string.Empty;
            StatusText = "Sending...";
            IsSuccessStatus = false;

            using var client = new HttpClient();
            var request = new HttpRequestMessage(new HttpMethod(SelectedMethod), Url);

            foreach (var h in RequestHeaders)
            {
                if (!string.IsNullOrWhiteSpace(h.Key))
                {
                    request.Headers.TryAddWithoutValidation(h.Key, h.Value);
                }
            }

            if (!string.IsNullOrEmpty(RequestBody) && SelectedMethod != "GET")
            {
                request.Content = new StringContent(RequestBody);

                // Optionally set Content-Type if not in headers
                if (!RequestHeaders.Any(h => h.Key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase)))
                {
                    request.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
                }
            }

            try
            {
                var policy = Policy<HttpResponseMessage>
                    .Handle<HttpRequestException>()
                    .OrResult(r => !r.IsSuccessStatusCode)
                    .RetryAsync(3);

                var response = await policy.ExecuteAsync(async () => await client.SendAsync(request));
                
                StatusText = $"{(int)response.StatusCode} {response.ReasonPhrase}";
                IsSuccessStatus = response.IsSuccessStatusCode;
                
                ResponseBody = await response.Content.ReadAsStringAsync();

                foreach (var h in response.Headers)
                {
                    ResponseHeaders.Add(new Header { Key = h.Key, Value = string.Join(", ", h.Value) });
                }

                foreach (var h in response.Content.Headers)
                {
                    ResponseHeaders.Add(new Header { Key = h.Key, Value = string.Join(", ", h.Value) });
                }
            }
            catch (Exception ex)
            {
                ResponseBody = $"Error: {ex.Message}";
            }
        }
    }
}