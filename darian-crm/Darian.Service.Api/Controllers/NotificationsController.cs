using Darian.Service.Api.Helpers;
using Darian.Service.Application.Common.Notifications;
using Darian.Service.Persistence.Migrations;
using Microsoft.AspNetCore.Mvc;

namespace Darian.Service.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController(INotificationService notificationService) : ControllerBase
{
    [HttpGet("messages")]
    public async Task<IActionResult> GetMessagesAsync([FromQuery] string? deviceId, CancellationToken cancellationToken = default)
    {
        return Ok(
            new Response
            {
                Code = 200,
                Message = "Success",
                Data = await notificationService.GetMessagesAsync(deviceId, cancellationToken)
            });
    }

    [HttpPost("mark-as-read/{messageId}")]
    public async Task<IActionResult> MarkAsReadAsync([FromRoute] string messageId, CancellationToken cancellationToken = default)
    {
        await notificationService.MarkAsReadAsync(messageId, cancellationToken);
        return Ok(new Response { Code = 200, Message = "Success", Data = true });
    }
}