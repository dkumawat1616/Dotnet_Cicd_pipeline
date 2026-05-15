using System.Text.Json;
using Amazon.SQS;
using Amazon.SQS.Model;

namespace DotnetAwsDemo.Services
{
    public record NotificationMessage(string Subject, string Body, DateTime PublishedAt);

    public class Worker : BackgroundService
    {
        private readonly IAmazonSQS _sqsClient;
        private readonly ILogger<Worker> _logger;
        private readonly string _queueUrl;

        private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

        public Worker(IAmazonSQS sqsClient, IConfiguration config, ILogger<Worker> logger)
        {
            _sqsClient = sqsClient;
            _logger = logger;
            _queueUrl = config["SQS_QUEUE_URL"]!;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await PollAsync(stoppingToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogError(ex, "Worker polling error, retrying in 5s");
                    await Task.Delay(5000, stoppingToken);
                }
            }
        }

        private async Task PollAsync(CancellationToken stoppingToken)
        {
            var response = await _sqsClient.ReceiveMessageAsync(new ReceiveMessageRequest
            {
                QueueUrl = _queueUrl,
                MaxNumberOfMessages = 10,
                WaitTimeSeconds = 20
            }, stoppingToken);

            foreach (var message in response.Messages)
            {
                try
                {
                    var payload = UnwrapSnsEnvelope(message.Body);
                    await ProcessAsync(payload, stoppingToken);
                    await _sqsClient.DeleteMessageAsync(_queueUrl, message.ReceiptHandle, stoppingToken);
                }
                catch (Exception ex)
                {
                    // Do NOT delete — retried after visibility timeout (60s)
                    _logger.LogError(ex, "Failed to process message {MessageId}", message.MessageId);
                }
            }
        }

        private Task ProcessAsync(string payload, CancellationToken ct)
        {
            var notification = JsonSerializer.Deserialize<NotificationMessage>(payload, _jsonOptions);

            if (notification is not null)
                _logger.LogInformation("Processing notification — Subject: {Subject}, Body: {Body}, At: {At}",
                    notification.Subject, notification.Body, notification.PublishedAt);
            else
                _logger.LogWarning("Unknown message format: {Payload}", payload);

            // TODO: replace with your real business logic (e.g. send email, update DB, etc.)
            return Task.CompletedTask;
        }

        private static string UnwrapSnsEnvelope(string body)
        {
            try
            {
                var envelope = JsonDocument.Parse(body);
                if (envelope.RootElement.TryGetProperty("Message", out var inner))
                    return inner.GetString() ?? body;
            }
            catch (JsonException) { }

            return body;
        }
    }
}
