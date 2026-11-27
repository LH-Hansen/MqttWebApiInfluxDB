using InfluxDB.Client;
using InfluxDB.Client.Api.Domain;
using InfluxDB.Client.Writes;
using Microsoft.Extensions.Configuration;
using Services.MqttService;

namespace Services.InfluxDBService;

public class InfluxDBService : IInfluxDBService, IDisposable
{
    private readonly InfluxDBClient _client;
    private readonly string _bucket;
    private readonly string _org;

    public InfluxDBService(IConfiguration configuration)
    {
        string url = configuration["InfluxDB:Url"]!;
        string token = configuration["InfluxDB:Token"]!;
        _bucket = configuration["InfluxDB:Bucket"]!;
        _org = configuration["InfluxDB:Org"]!;
        _client = new InfluxDBClient(url, token);
    }


    public async Task Write(Telemetry telemetry)
    {
        telemetry.Time = DateTime.UtcNow;

        var point = PointData.Measurement("telemetry")
            .Field("temperature", telemetry.Temperature)
            .Field("humidity", telemetry.Humidity)
            .Field("pressure", telemetry.Pressure)
            .Field("light", telemetry.Light)
            .Field("servoState", telemetry.ServoState)
            .Timestamp(telemetry.Time, WritePrecision.Ns);

        await _client.GetWriteApiAsync().WritePointAsync(point, _bucket, _org);
    }



    public async Task<List<Telemetry>> QueryDB()
    {
        string query = $"""
        from(bucket: "{_bucket}")
          |> range(start: 0)
          |> filter(fn: (r) => r._measurement == "telemetry")
          |> pivot(rowKey: ["_time"], columnKey: ["_field"], valueColumn: "_value")
          |> sort(columns: ["_time"])
        """;

        var tables = await _client.GetQueryApi().QueryAsync(query, _org);

        return tables.SelectMany(table => table.Records)
            .Select(record => new Telemetry
            {
                Temperature = Convert.ToDouble(record.GetValueByKey("temperature")),
                Humidity = Convert.ToDouble(record.GetValueByKey("humidity")),
                Pressure = record.GetValueByKey("pressure") is null
                    ? 0 : Convert.ToDouble(record.GetValueByKey("pressure")),
                Light = record.GetValueByKey("light") is null
                    ? 0 : Convert.ToInt32(record.GetValueByKey("light")),
                ServoState = record.GetValueByKey("servoState") is null
                    ? 0 : Convert.ToInt32(record.GetValueByKey("servoState")),
                Time = record.GetTimeInDateTime()!.Value
            }).ToList();
    }


    public void Dispose() => _client.Dispose();
}
