# MQTT Exercises 1–3: local Docker InfluxDB

**Simple school exercise** using .NET 8, MQTTnet, InfluxDB 2, and Minimal API.

## Run

1. Install/start **Docker Desktop**.
2. From this folder in PowerShell run: `docker compose up -d`
3. Open <http://localhost:8086> (user `student`, password `local-dev-password-123`). The setup creates organization `school` and bucket `telemetry` automatically.
4. Open `MqttWebApiInfluxDB.sln` in Visual Studio and set **WebApiMqtt** as startup project, or run `dotnet run --project WebApiMqtt`.
5. Open <http://localhost:5087/swagger>.

**MQTTX**: connect to `broker.hivemq.com`, port `1883`, and publish JSON to topic `school/demo/telemetry`:

```json
{"Temperature":23.5,"Humidity":56.2}
```

The background worker receives the MQTT message and saves the point to Docker InfluxDB. The console shows `Saved: ...`. Swagger **GET /telemetry** returns a JSON list with `temperature`, `humidity`, and `time` (UTC). In InfluxDB UI, use **Data Explorer** to inspect the `telemetry` bucket and `telemetry` measurement.

**POST /servo?state=on** or `off` sends the corresponding message to `school/demo/servo`; subscribe to that topic in MQTTX to confirm. The older `MqttConsole` project still performs exercise 1.

## Files to understand

- `Services/InfluxDBService/IInfluxDBService.cs`: `Write` and `QueryDB` method declarations.
- `Services/InfluxDBService/InfluxDBService.cs`: **Write by Point** and one Flux query to read all readings. Two fields are pivoted into a single Telemetry record.
- `Services/MqttService/MqttClientWorker.cs`: background MQTT subscription and DI-injected database service.
- `WebApiMqtt/Program.cs`: singleton service and two endpoints.
- `WebApiMqtt/appsettings.json`: database connection settings.
- `compose.yaml`: local InfluxDB 2 instance with persistent volumes.

## Notes

- Local demo credentials are intentionally simple and committed to files: **development only**. Change both token values together before use on shared machines. Do not expose the InfluxDB port publicly.
- The `influxdb:2` image (not `latest`) is deliberate: this assignment's C# client and Flux query target **InfluxDB 2**. InfluxDB 3 uses different API/query patterns.
- `QueryDB()` retrieves **all** saved telemetry, as requested. For real systems, limit the time window/number of results.
- The public HiveMQ broker has shared topics; change the constants in `MqttSettings.cs` if others publish to them. For HiveMQ Cloud, use the `MQTT_HOST`, `MQTT_USER`, `MQTT_PASSWORD` environment variables explained in that file.
- To stop InfluxDB: `docker compose down`. Data survives in Docker volumes. To also delete **all** local InfluxDB data: `docker compose down -v`.
- Start the Docker container **before** starting the API. Build and live broker/database tests have not been executed here.

References: <https://docs.influxdata.com/influxdb/v2/install/use-docker-compose/> and <https://github.com/influxdata/influxdb-client-csharp>.
