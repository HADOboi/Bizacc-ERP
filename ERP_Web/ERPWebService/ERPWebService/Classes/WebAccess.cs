using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;

namespace ERPWebAPI
{
    public class WebAccess
    {
        private static readonly HttpClient client = new HttpClient();
        public async System.Threading.Tasks.Task<string> GetTokenAsync(string userName, string passowrd, string baseURL)
        {
            var request = HttpContext.Current.Request;
            var values = new Dictionary<string, string>
              {
                  { "username", userName },
                  { "password", passowrd },
                  { "grant_type", "password" }
              };

            var content = new FormUrlEncodedContent(values);

            var response = await client.PostAsync(baseURL + "/token", content);

            return await response.Content.ReadAsStringAsync();
        }
    }
}