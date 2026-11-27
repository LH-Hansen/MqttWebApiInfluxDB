
using MQTTnet;

namespace Services.MqttService;

public static class MqttSettings
{
    public const string TelemetryTopic = "school/demo/telemetry";
    public const string ServoTopic = "school/demo/servo";
    public const string TextTopic = "school/demo/text";

    public static MqttClientOptions CreateOptions()
    {
        return new MqttClientOptionsBuilder()
            .WithClientId($"school-{Guid.NewGuid():N}")
            .WithTcpServer("10.131.97.60", 1883)
            .WithCredentials("itdata", "datait")
            .Build();
    }
}
