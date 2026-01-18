using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;

namespace EventBus.Kafka;

public abstract class KafkaConsumerService<T> : BackgroundService where T : class
{
    private readonly IConsumer<string, string> _consumer;
    private readonly string _topicName;

    protected KafkaConsumerService(string topicName)
    {
        _topicName = topicName;

        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = "localhost:9092",
            GroupId = "default",
            ClientId = "kafka-client",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            SessionTimeoutMs = 45000,
            HeartbeatIntervalMs = 15000,
            MaxPollIntervalMs = 300000,
            SecurityProtocol = SecurityProtocol.Plaintext,
            EnablePartitionEof = false
        };

        _consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _consumer.Subscribe(_topicName);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var consumeResult = _consumer.Consume(TimeSpan.FromMilliseconds(1000));
                    
                    if (consumeResult?.Message != null)
                    {
                        await ProcessMessageAsync(consumeResult);
                    }
                }
                catch (ConsumeException ex)
                {
                    await Task.Delay(5000, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break; // Expected when cancellation is requested
                }
                catch (Exception ex)
                {
                    await Task.Delay(5000, stoppingToken);
                }
            }
        }
        finally
        {
            _consumer.Close();
        }
    }

    private async Task ProcessMessageAsync(ConsumeResult<string, string> consumeResult)
    {
        var message = consumeResult.Message;
        
        try
        {
            var eventData = JsonConvert.DeserializeObject<T>(message.Value);
            if (eventData == null)
            {
                _consumer.Commit(consumeResult);
                return;
            }

            await HandleEventAsync(eventData);

            _consumer.Commit(consumeResult);
            
        }
        catch (JsonException ex)
        {
            _consumer.Commit(consumeResult);
        }
        catch (Exception ex)
        {
            throw;
        }
    }
    protected abstract Task HandleEventAsync(T eventData);

    public override void Dispose()
    {
        _consumer?.Dispose();
        base.Dispose();
    }
}