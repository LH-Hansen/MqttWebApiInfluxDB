using MQTTnet;
using Services.MqttService;
using System.Text;
using System.Text.Json;

using var client = new MqttClientFactory().CreateMqttClient();

client.ApplicationMessageReceivedAsync += e =>
{
    string payload = Encoding.UTF8.GetString(e.ApplicationMessage.Payload.ToArray());
    Console.WriteLine($"Received [{e.ApplicationMessage.Topic}]: {payload}");

    if (e.ApplicationMessage.Topic == MqttSettings.TelemetryTopic)
    {
        try
        {
            Telemetry? data = JsonSerializer.Deserialize<Telemetry>(payload,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (data != null)
                Console.WriteLine($"Temperature: {data.Temperature}; Humidity: {data.Humidity}");
        }
        catch (JsonException) { Console.WriteLine("Invalid JSON"); }
    }
    return Task.CompletedTask;
};

await client.ConnectAsync(MqttSettings.CreateOptions());
await client.SubscribeAsync(new MqttClientSubscribeOptionsBuilder()
    .WithTopicFilter(MqttSettings.TextTopic)
    .WithTopicFilter(MqttSettings.TelemetryTopic)
    .WithTopicFilter(MqttSettings.ServoTopic)
    .Build());
Console.WriteLine("Connected. Send messages from MQTTX, or type on/off to publish to servo. Type q to quit.");

while (true)
{
    string? input = Console.ReadLine()?.Trim().ToLowerInvariant();
    if (input == "q" || input == null) break;
    if (input != "on" && input != "off") continue;

    var message = new MqttApplicationMessageBuilder()
        .WithTopic(MqttSettings.ServoTopic)
        .WithPayload(input)
        .Build();
    await client.PublishAsync(message);
    Console.WriteLine($"Published: {input}");
}

await client.DisconnectAsync();
