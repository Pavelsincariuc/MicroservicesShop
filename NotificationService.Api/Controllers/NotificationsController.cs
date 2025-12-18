using Microsoft.AspNetCore.Mvc;
using NotificationService.Api.Data;
using NotificationService.Api.Models;

namespace NotificationService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        // POST api/notifications/send
        [HttpPost("send")]
        public ActionResult Send(Notification model)
        {
            model.Id = NotificationsStore.Counter++;
            model.SentAt = DateTime.UtcNow;

            NotificationsStore.Notifications.Add(model);

            return Ok(new
            {
                status = "sent",
                id = model.Id
            });
        }

        // GET api/notifications
        [HttpGet]
        public ActionResult<IEnumerable<Notification>> GetAll()
        {
            return Ok(NotificationsStore.Notifications
                .OrderByDescending(n => n.SentAt));
        }

        // GET api/notifications/user/{userId}
        [HttpGet("user/{userId}")]
        public ActionResult<IEnumerable<Notification>> ByUser(string userId)
        {
            var list = NotificationsStore.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.SentAt)
                .ToList();

            return Ok(list);
        }
    }
}

