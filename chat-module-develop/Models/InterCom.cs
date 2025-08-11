using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ChatModule.Models
{
    public class InterCom
    {
        public string Response { get; set; }
        public string IP { get; set; }
        private readonly IHttpClientFactory _clientFactory;
        private readonly string bearer = "Bearer eyJhbGciOiJIUzUxMiIsInR5cCI6IkpXVCJ9.eyJyb2xlIjpbIlNVUEVSIiwiU3VwZXJBZG1pbiJdLCJuYW1laWQiOiIxMyIsInVuaXF1ZV9uYW1lIjoiYW5jaGl0IiwibmJmIjoxNzUxMjY4NDk5LCJleHAiOjE3ODI4MDQ0OTksImlhdCI6MTc1MTI2ODQ5OX0.HLZ6MXRVEiQnPUjzKuf3lD74IfJOJ3sIwpVp_v5IQd5wn3PhU7PMJuMiCafKfv0BGKj3pXd_3gh6Esfm4Mtxxw";

        public InterCom(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
            //IP = "http://89.148.54.119";
            //IP = "http://192.168.55.58";
            IP = "http://15.185.143.138";
        }

        public async Task<Object> SetCallStatus(int callId, int userId, int status) {
            var authPort = Environment.GetEnvironmentVariable("CallsModuleExternalPort");
            var url = $"{IP}:{authPort}/api/Calls/set_internal_status";
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("Accept", "application/json");
            request.Headers.Add("Authorization", bearer);
            request.Content = new StringContent(
                "{'CallId': "+callId+", 'UserId':" + userId + ", 'Status': "+ status +"}",
                Encoding.UTF8,
                "application/json"//Json(userIds).ToString()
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

        public async Task<Object> GetUsersByRange(int[] userIds)
        {
            //var url = "http://89.148.54.119:32513/api/Users/range";
            //var url = "http://203.170.68.66:31513/api/Users/range";
            var authPort = Environment.GetEnvironmentVariable("AuthModuleExternalPort");
            var url = $"{IP}:{authPort}/api/Users/range";
            
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("Accept", "application/json");
            request.Headers.Add("Authorization", bearer);
            string ids = String.Join(",", userIds.Select(p => p.ToString()).ToArray());
            request.Content = new StringContent(
                "[" + ids + "]",
                Encoding.UTF8,
                "application/json"//Json(userIds).ToString()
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

        public async Task<Object> GetKeys(int[] gIds)
        {
            //var authPort = 31519;//Environment.GetEnvironmentVariable("AuthModuleExternalPort");
            var authPort = 5009;//Environment.GetEnvironmentVariable("AuthModuleExternalPort");
            var url = $"{IP}:{authPort}/api/Keys/groups";

            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("Accept", "application/json");
            request.Headers.Add("Authorization", bearer);
            string ids = String.Join(",", gIds.Select(p => p.ToString()).ToArray());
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

        public async Task<Object> AddKey(int groupId)
        {
            var authPort = 5009;// Key port _ not auth port    //Environment.GetEnvironmentVariable("AuthModuleExternalPort");
           // var authPort = Environment.GetEnvironmentVariable("AuthModuleExternalPort");
            var url = $"{IP}:{authPort}/api/Keys";

            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("Accept", "application/json");
            request.Headers.Add("Authorization", bearer);
            request.Content = new StringContent(
                "" + groupId + "",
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
