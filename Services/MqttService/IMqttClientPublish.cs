namespace Services.MqttService;

public interface IMqttClientPublish
{
    Task Publish_Application_Message(string state);
}
