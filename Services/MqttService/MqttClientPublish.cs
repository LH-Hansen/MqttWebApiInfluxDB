using MQTTnet;

namespace Services.MqttService;

public class MqttClientPublish : IMqttClientPublish
{
    public async Task Publish_Application_Message(string state)
    {
        using var client = new MqttClientFactory().CreateMqttClient();
        await client.ConnectAsync(MqttSettings.CreateOptions());

        var message = new MqttApplicationMessageBuilder()
            .WithTopic(MqttSettings.ServoTopic)
            .WithPayload(state)
            .Build();

        await client.PublishAsync(message);
        await client.DisconnectAsync();
    }
}
