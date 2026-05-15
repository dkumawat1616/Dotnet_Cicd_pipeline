using Amazon.SimpleNotificationService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotnetAwsDemo.Controllers
{
    public record PublishRequest(string Subject, string Body);
    [ApiController]
    [Authorize]
    [Route("[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly IAmazonSimpleNotificationService _snsClient;
        private readonly string _topicArn;

        public NotificationController(IAmazonSimpleNotificationService snsClient, IConfiguration config)
        {
            _snsClient = snsClient;
            _topicArn = config["SNS_TOPIC_ARN"]!;
        }

        [HttpPost("publish")]
        public async Task<IActionResult> Publish([FromBody] PublishRequest request)
        {
            var payload = System.Text.Json.JsonSerializer.Serialize(new
            {
                request.Subject,
                request.Body,
                PublishedAt = DateTime.UtcNow
            });

            var response = await _snsClient.PublishAsync(new Amazon.SimpleNotificationService.Model.PublishRequest
            {
                TopicArn = _topicArn,
                Message = payload,
                Subject = request.Subject
            });

            return Ok(new { MessageId = response.MessageId });
        }
    }
}
