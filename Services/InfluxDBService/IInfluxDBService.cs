using Services.MqttService;

namespace Services.InfluxDBService;

public interface IInfluxDBService
{
    Task Write(Telemetry telemetry);
    Task<List<Telemetry>> QueryDB();
}
