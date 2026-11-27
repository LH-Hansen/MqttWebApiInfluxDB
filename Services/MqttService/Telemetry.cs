
namespace Services.MqttService;

public class Telemetry
{
    public double Temperature { get; set; }
    public double Humidity { get; set; }
    public double Pressure { get; set; }
    public int Light { get; set; }
    public int ServoState { get; set; }
    public DateTime Time { get; set; }
}
