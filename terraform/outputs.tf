output "ecr_repository_url" {
  value = aws_ecr_repository.api.repository_url
}

output "ecs_cluster_name" {
  value = aws_ecs_cluster.main.name
}

output "sns_topic_arn" {
  value = aws_sns_topic.app_topic.arn
}

output "sqs_queue_url" {
  value = aws_sqs_queue.worker_queue.url
}