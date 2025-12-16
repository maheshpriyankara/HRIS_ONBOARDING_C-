using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace HRIS.Web.Controllers
{
    public class TestController : Controller
    {
        private readonly HttpClient _httpClient;

        public TestController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("PythonApi");
        }

        public async Task<IActionResult> Index()
        {
            var results = "<h1>Python API Connection Test</h1>";
            
            // Test 1: Basic connection
            results += "<h2>1. Testing connection to Python API root...</h2>";
            try
            {
                var response = await _httpClient.GetAsync("");
                results += $"<p>Status Code: {response.StatusCode}</p>";
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    results += $"<p>Response: {content}</p>";
                }
                else
                {
                    results += $"<p>Error: {response.ReasonPhrase}</p>";
                    var errorContent = await response.Content.ReadAsStringAsync();
                    results += $"<p>Error Content: {errorContent}</p>";
                }
            }
            catch (HttpRequestException ex)
            {
                results += $"<p>HTTP Request Error: {ex.Message}</p>";
                if (ex.InnerException != null)
                {
                    results += $"<p>Inner Exception: {ex.InnerException.Message}</p>";
                }
            }
            catch (Exception ex)
            {
                results += $"<p>General Error: {ex.Message}</p>";
            }

            // Test 2: Health endpoint
            results += "<h2>2. Testing health endpoint...</h2>";
            try
            {
                var response = await _httpClient.GetAsync("health");
                results += $"<p>Status Code: {response.StatusCode}</p>";
                var content = await response.Content.ReadAsStringAsync();
                results += $"<p>Response: {content}</p>";
            }
            catch (Exception ex)
            {
                results += $"<p>Error: {ex.Message}</p>";
            }

            // Test 3: Jobs endpoint
            results += "<h2>3. Testing jobs endpoint...</h2>";
            try
            {
                var response = await _httpClient.GetAsync("api/jobs");
                results += $"<p>Status Code: {response.StatusCode}</p>";
                var content = await response.Content.ReadAsStringAsync();
                results += $"<p>Response: {content}</p>";
                
                // Try to parse
                try
                {
                    var json = JsonConvert.DeserializeObject<dynamic>(content);
                    results += "<p>✓ Successfully parsed as JSON</p>";
                }
                catch (JsonException jex)
                {
                    results += $"<p>✗ JSON Parse Error: {jex.Message}</p>";
                }
            }
            catch (Exception ex)
            {
                results += $"<p>Error: {ex.Message}</p>";
            }

            return Content(results, "text/html");
        }
    }
}