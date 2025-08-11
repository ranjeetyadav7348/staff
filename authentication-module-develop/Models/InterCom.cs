using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace AuthenticationModule.Models
{
    public class InterCom
    {
		public string Response { get; set; }
        public string IP { get; set; }
		private readonly IHttpClientFactory _clientFactory;

		public InterCom(IHttpClientFactory clientFactory)
		{
			_clientFactory = clientFactory;
            IP = "http://15.185.143.138";
		}

		public async Task<Object> SendNotification(Notification notification, string type)
		{
			//var url = "http://203.170.68.66:31514/api/Groups/notification/"+type;
            //var url = "http://89.148.54.119:32514/api/Groups/notification/"+type;
            var authPort = Environment.GetEnvironmentVariable("ChatModuleExternalPort");
            var url = $"{IP}:{authPort}/api/Groups/notification/"+type;
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            var notificationStr = JsonConvert.SerializeObject(notification);

            System.Console.WriteLine($"Notification: {notificationStr}");
            request.Headers.Add("Accept", "application/json");
			request.Content = new StringContent(
				notificationStr,
				Encoding.UTF8,
				"application/json"
			);

			
			var client = _clientFactory.CreateClient();
			var response = await client.SendAsync(request);
			if (response.IsSuccessStatusCode)
			{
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
