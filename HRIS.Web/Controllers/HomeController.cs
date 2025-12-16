using Microsoft.AspNetCore.Mvc;
using HRIS.Web.Services;

namespace HRIS.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IPythonApiService _pythonApiService;

        public HomeController(IPythonApiService pythonApiService)
        {
            _pythonApiService = pythonApiService;
        }

        public async Task<IActionResult> Index()
        {
            var apiStatus = await _pythonApiService.IsApiHealthyAsync();
            ViewBag.ApiStatus = apiStatus;
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}