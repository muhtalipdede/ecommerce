using Confluent.Kafka;
using Confluent.Kafka.Admin;
using EventBus.Abstractions;
using Newtonsoft.Json;
namespace EventBus.Kafka;

public class KafkaEventBus : IEventBus, IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly IAdminClient _adminClient;
    private readonly ProducerConfig _config;
    private readonly HashSet<string> _createdTopics = new();
    private readonly object _lock = new();
    private bool _disposed;

    public KafkaEventBus()
    {
        _config = new ProducerConfig
        {
            BootstrapServers = "localhost:9092",
            ClientId = "kafka-client",
            Acks = Acks.All,
            EnableIdempotence = true,
            MaxInFlight = 1,
            MessageTimeoutMs = 30000,
            RequestTimeoutMs = 10000,
            RetryBackoffMs = 1000,
            MessageMaxBytes = 1048576, // 1MB
            CompressionType = CompressionType.Snappy,
            SecurityProtocol = SecurityProtocol.Plaintext,
            EnableSslCertificateVerification = false,
            SocketKeepaliveEnable = true
        };

        _producer = new ProducerBuilder<string, string>(_config)
            .SetErrorHandler((_, error) =>
            {
                Console.Error.WriteLine($"Kafka producer error: {error.Reason}");
            })
            .Build();

        // Admin client for topic management
        _adminClient = new AdminClientBuilder(new AdminClientConfig
        {
            BootstrapServers = _config.BootstrapServers
        }).Build();

        Console.WriteLine($"Kafka EventBus initialized with servers: {_config.BootstrapServers}");
    }

    public async Task PublishAsync<T>(string topic, T @event) where T : class
    {
        await PublishAsync(@event, topic);
    }

    public async Task PublishAsync<T>(T @event, string routingKey) where T : class
    {
        if (@event == null)
            throw new ArgumentNullException(nameof(@event));

        if (string.IsNullOrWhiteSpace(routingKey))
            throw new ArgumentException("Routing key cannot be null or empty", nameof(routingKey));

        try
        {
            await EnsureTopicExistsAsync(routingKey);

            var eventType = @event.GetType().Name;

            var eventData = JsonConvert.SerializeObject(@event);

            var message = new Message<string, string>
            {
                Key = eventType,
                Value = eventData,
                Headers = new Headers
                {
                    { "EventType", System.Text.Encoding.UTF8.GetBytes(eventType) },
                    { "Timestamp", System.Text.Encoding.UTF8.GetBytes(DateTimeOffset.UtcNow.ToString("O")) },
                    { "CorrelationId", System.Text.Encoding.UTF8.GetBytes(Guid.NewGuid().ToString()) }
                }
            };

            var deliveryResult = await _producer.ProduceAsync(routingKey, message);

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error publishing event to Kafka topic {routingKey}: {ex.Message}");
            throw;
        }
    }

    private async Task EnsureTopicExistsAsync(string topicName)
    {
        lock (_lock)
        {
            if (_createdTopics.Contains(topicName))
            {
                return; // Topic already verified to exist
            }
        }

        try
        {
            var metadata = _adminClient.GetMetadata(topicName, TimeSpan.FromSeconds(5));
            var topicExists = metadata.Topics.Any(t => t.Topic == topicName && !t.Error.IsError);

            if (!topicExists)
            {
                Console.WriteLine($"Creating topic {topicName}");

                var topicSpec = new TopicSpecification
                {
                    Name = topicName,
                    NumPartitions = 3, // Default partition count
                    ReplicationFactor = 1, // For single-broker setup
                    Configs = new Dictionary<string, string>
                    {
                        ["cleanup.policy"] = "delete",
                        ["retention.ms"] = "604800000" // 7 days
                    }
                };

                await _adminClient.CreateTopicsAsync(new[] { topicSpec });
                Console.WriteLine($"Topic {topicName} created successfully");
            }

            lock (_lock)
            {
                _createdTopics.Add(topicName);
            }
        }
        catch (CreateTopicsException ex)
        {
            // Check if the error is because topic already exists
            var topicResult = ex.Results.FirstOrDefault(r => r.Topic == topicName);
            if (topicResult?.Error?.Code == ErrorCode.TopicAlreadyExists)
            {
                Console.WriteLine($"Topic {topicName} already exists");
                lock (_lock)
                {
                    _createdTopics.Add(topicName);
                }
            }
            else
            {
                Console.WriteLine($"Failed to create topic {topicName}: {ex.Message}");
                throw;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error while ensuring topic {topicName} exists: {ex.Message}");
            throw;
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            try
            {
                _producer?.Flush(TimeSpan.FromSeconds(10));
                _producer?.Dispose();
                _adminClient?.Dispose();
                Console.WriteLine("Kafka EventBus disposed successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error disposing Kafka EventBus: {ex.Message}");
            }
            finally
            {
                _disposed = true;
            }
        }
    }
}
