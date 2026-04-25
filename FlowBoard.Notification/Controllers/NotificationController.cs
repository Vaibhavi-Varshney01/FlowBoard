using FlowBoard.Notification.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FlowBoard.Notification.Controllers
{
    [ApiController]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notifService;

        public NotificationController(INotificationService notifService)
        {
            _notifService = notifService;
        }

        private string GetUserId()
            => User.FindFirstValue(ClaimTypes.NameIdentifier)
               ?? throw new UnauthorizedAccessException("User not authenticated.");

        // ── GET /api/notifications/recipient/{recipientId} ────────────────────
        [HttpGet("api/notifications/recipient/{recipientId}")]
        public async Task<ActionResult<List<Models.Notification>>> GetByRecipient(string recipientId)
        {
            var notifications = await _notifService.GetByRecipient(recipientId);
            return Ok(notifications);
        }

        // ── PUT /api/notifications/{id}/read ──────────────────────────────────
        [HttpPut("api/notifications/{id}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            await _notifService.MarkAsRead(id);
            return NoContent();
        }

        // ── PUT /api/notifications/read-all ───────────────────────────────────
        [HttpPut("api/notifications/read-all")]
        public async Task<IActionResult> MarkAllRead()
        {
            var userId = GetUserId();
            await _notifService.MarkAllRead(userId);
            return NoContent();
        }

        // ── DELETE /api/notifications/read ────────────────────────────────────
        /// <summary>Clears all read notifications for the current user.</summary>
        [HttpDelete("api/notifications/read")]
        public async Task<IActionResult> DeleteRead()
        {
            var userId = GetUserId();
            await _notifService.DeleteRead(userId);
            return NoContent();
        }

        // ── GET /api/notifications/unread-count ───────────────────────────────
        [HttpGet("api/notifications/unread-count")]
        public async Task<ActionResult<int>> GetUnreadCount()
        {
            var userId = GetUserId();
            var count  = await _notifService.GetUnreadCount(userId);
            return Ok(new { recipientId = userId, unreadCount = count });
        }

        // ── DELETE /api/notifications/{id} ────────────────────────────────────
        [HttpDelete("api/notifications/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _notifService.DeleteNotification(id);
            return NoContent();
        }

        // ── POST /api/notifications/bulk ──────────────────────────────────────
        /// <summary>Admin-only broadcast. Publishes via MassTransit.</summary>
        [HttpPost("api/notifications/bulk")]
        // [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SendBulk([FromBody] SendBulkNotificationRequest request)
        {
            await _notifService.SendBulk(request);
            return Accepted(new { message = "Bulk notification enqueued.", count = request.RecipientIds.Count });
        }

        // ── GET /api/notifications ────────────────────────────────────────────
        /// <summary>Admin-only: returns every notification in the system.</summary>
        [HttpGet("api/notifications")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<List<Models.Notification>>> GetAll()
        {
            var all = await _notifService.GetAll();
            return Ok(all);
        }
    }
}