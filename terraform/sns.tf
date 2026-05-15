resource "aws_sns_topic" "app_topic" {
  name = "app-notification-topic"
}

resource "aws_sqs_queue" "worker_queue" {
  name                       = "worker-processing-queue"
  visibility_timeout_seconds = 60
  message_retention_seconds  = 345600
}

resource "aws_sns_topic_subscription" "sns_to_sqs" {
  topic_arn = aws_sns_topic.app_topic.arn
  protocol  = "sqs"
  endpoint  = aws_sqs_queue.worker_queue.arn
}