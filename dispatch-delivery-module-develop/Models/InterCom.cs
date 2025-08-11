using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace DispatchDeliveryModule.Models
{
    public class InterCom
    {
        public string Response { get; set; }
        public string IP { get; set; }
        private readonly IHttpClientFactory _clientFactory;
        private readonly string bearer = "Bearer eyJhbGciOiJIUzUxMiIsInR5cCI6IkpXVCJ9.eyJyb2xlIjpbIlNVUEVSIiwiU3VwZXJBZG1pbiJdLCJuYW1laWQiOiIxIiwidW5pcXVlX25hbWUiOiJzdXBlciIsIm5iZiI6MTYzMDgzOTkxOSwiZXhwIjoxNjYyMzc1OTE5LCJpYXQiOjE2MzA4Mzk5MTl9.F-rWQ4BiLvAQRuSRlTs5sJ0QDW4hhbkcncgxCfmBUh66Xe0s9VlTbpTj4AwO9bEjV94mVNs6fJHK25rxvsZ9Cw";

        public InterCom(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
            //IP = "http://203.170.68.66";
            IP = "http://15.185.143.138";
        }

        public async Task<Object> GetUsersByRange(int[] userIds)
        {
            //var url = $"{IP}:32513/api/Users/range";
            var url = $"{IP}:{Environment.GetEnvironmentVariable("AuthModuleExternalPort")}/api/Users/range";
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("Accept", "application/json");
            request.Headers.Add("Authorization", bearer);
            string ids = String.Join(",", userIds.Select(p => p.ToString()).ToArray());
            request.Content = new StringContent(
                "[" + ids + "]",
                Encoding.UTF8,
                "application/json"
            );
            System.Console.Write(request);
            var client = _clientFactory.CreateClient();
            var response = await client.SendAsync(request);
            System.Console.Write(response);
            if (response.IsSuccessStatusCode)
            {
                System.Console.WriteLine($"Response Code: {response.StatusCode}");
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var responseStream = await response.Content.ReadAsStringAsync();
                    Response = responseStream;
                    return null;
                }
                else
                {
                    Response = null;
                    return null;
                }
            }
            else
            {
                Response = null;
                return null;
            }
        }

        public async Task<Object> SendNotification(Notification notification, string type)
        {
            //var url = $"{IP}:32514/api/Groups/notification/"+type;
            var url = $"{IP}:{Environment.GetEnvironmentVariable("ChatModuleExternalPort")}/api/Groups/notification/" + type;
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            var notificationStr = JsonConvert.SerializeObject(notification);

            System.Console.WriteLine($"Notification: {notificationStr}");
            request.Headers.Add("Accept", "application/json");
            //request.Headers.Add("Authorization", "Bearer eyJhbGciOiJIUzUxMiIsInR5cCI6IkpXVCJ9.eyJyb2xlIjpbIlNVUEVSIiwiU3VwZXJBZG1pbiJdLCJuYW1laWQiOiIxIiwidW5pcXVlX25hbWUiOiJzdXBlciIsIm5iZiI6MTYzMDg0MDQ4MiwiZXhwIjoxNjYyMzc2NDgyLCJpYXQiOjE2MzA4NDA0ODJ9.1gCbNA7HDyBabmGmR-lsMUVD4oKtm0rppqo3hhjaW9hlJEeapW8CS5Esc6V2hM2IvGCp1aCWqdoch8KSPYRtxw");
            request.Content = new StringContent(
                notificationStr,
                Encoding.UTF8,
                "application/json"
            );


            System.Console.Write(request);
            var client = _clientFactory.CreateClient();
            var response = await client.SendAsync(request);
            System.Console.Write(response);
            if (response.IsSuccessStatusCode)
            {
                System.Console.WriteLine($"Response Code: {response.StatusCode}");
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var responseStream = await response.Content.ReadAsStringAsync();
                    Response = responseStream;
                    return null;
                }
                else
                {
                    Response = null;
                    return null;
                }
            }
            else
            {
                Response = null;
                return null;
            }
        }
    }
}
