using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Thesisscrapper.Services
{
    public class HtmlFetcher
    {
        private readonly HttpClient _http = new HttpClient();

        public HtmlFetcher()
        {
            _http.DefaultRequestHeaders.Add("User-Agent",
                "IranThesisBot/1.0 (+contact: you@example.com)");
        }

        public async Task<string> GetAsync(string url)
        {
            await Task.Delay(1200); // simple rate limiting

            var response = await _http.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var html = await response.Content.ReadAsStringAsync();
            return html;
        }
    }
}
