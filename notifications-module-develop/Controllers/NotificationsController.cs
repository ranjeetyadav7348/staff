using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using NotificationsModule.Models;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace NotificationsModule.Controllers
{
    public class NotificationsController : Controller
    {

        private INotificationRepository _notificationRepository;
        private IConfiguration _config;

        public NotificationsController(INotificationRepository notificationRepository, IConfiguration config)
        {
            _notificationRepository = notificationRepository;
            _config = config;
        }


        [HttpPost("add")]
        public IActionResult Add([FromForm] Notification notification)
        {
            return null;
        }
    }
}
