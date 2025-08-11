using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace AuthenticationModule.Models
{
    public class ConnectionService : IConnectionService
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly string _chatBaseUrl = "http://15.185.143.138:5007";

        public ConnectionService(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task<bool> IsUserConnectedAsync(int userId)
        {
            try
            {
                var client = _clientFactory.CreateClient();
                var response = await client.GetAsync($"{_chatBaseUrl}/api/connection/status/{userId}");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<ConnectionStatusResponse>(content);
                    return result?.IsConnected ?? false;
                }
                
                return false;
            }
            catch (Exception ex)
            {
                // Log the exception if needed
                System.Console.WriteLine($"Error checking connection status for user {userId}: {ex.Message}");
                return false;
            }
        }
    }

    public class ConnectionStatusResponse
    {
        public bool IsConnected { get; set; }
        public string Message { get; set; }
    }
}
