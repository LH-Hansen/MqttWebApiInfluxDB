
using Microsoft.Extensions.Hosting;
using MQTTnet;
using Services.InfluxDBService;
using System.Text.Json;

namespace Services.MqttService;

public class MqttClientWorker : BackgroundService
{
    private readonly IInfluxDBService _influxDB;

    public MqttClientWorker(IInfluxDBService influxDB)
    {
        _influxDB = influxDB;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        using var client = new MqttClientFactory().CreateMqttClient();

        client.ApplicationMessageReceivedAsync += async e =>
        {
            string payload = e.ApplicationMessage.ConvertPayloadToString();

            Console.WriteLine($"Received: {payload}");

            if (e.ApplicationMessage.Topic == MqttSettings.TelemetryTopic)
            {
                try
                {
                    Telemetry? telemetry =
                        JsonSerializer.Deserialize<Telemetry>(
                            payload,
                            new JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            });

                    if (telemetry != null)
                    {
                        await _influxDB.Write(telemetry);
                        Console.WriteLine("Telemetry saved to InfluxDB");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Telemetry error: {ex.Message}");
                }
            }
        };

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (!client.IsConnected)
                {
                    Console.WriteLine("Connecting to MQTT broker...");

                    var result = await client.ConnectAsync(
                        MqttSettings.CreateOptions(),
                        stoppingToken);

                    Console.WriteLine($"MQTT result: {result.ResultCode}");

                    if (client.IsConnected)
                    {
                        var options = new MqttClientSubscribeOptionsBuilder()
                            .WithTopicFilter(MqttSettings.TelemetryTopic)
                            .Build();

                        await client.SubscribeAsync(options, stoppingToken);

                        Console.WriteLine(
                            $"Subscribed to {MqttSettings.TelemetryTopic}");
                    }
                }
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                Console.WriteLine($"MQTT error: {ex.Message}");
            }

            try
            {
                await Task.Delay(5000, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        if (client.IsConnected)
            await client.DisconnectAsync();
    }
}
