using Microsoft.AspNetCore.Mvc;
using Assessment4.Services;

namespace Assessment4.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IMessageService _messageService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            IConfiguration configuration,
            IMessageService messageService,
            ILogger<HomeController> logger)
        {
            _configuration = configuration;
            _messageService = messageService;
            _logger = logger;
        }

        public IActionResult Index()
        {
            // Read from appsettings
            var appName = _configuration["AppSettings:AppName"];
            var version = _configuration["AppSettings:Version"];

            // Get message from custom service
            var message = _messageService.GetMessage();

            // Logging
            _logger.LogInformation("Home page accessed.");

            ViewBag.AppName = appName;
            ViewBag.Version = version;
            ViewBag.Message = message;

            return View();
        }
    }
}
