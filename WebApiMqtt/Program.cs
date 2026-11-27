using Services.InfluxDBService;
using Services.MqttService;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IInfluxDBService, InfluxDBService>();
builder.Services.AddHostedService<MqttClientWorker>();
builder.Services.AddSingleton<IMqttClientPublish, MqttClientPublish>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("/servo", async (string state, IMqttClientPublish publisher) =>
{
    state = state.ToLowerInvariant();
    if (state != "on" && state != "off")
        return Results.BadRequest("Use on or off");

    await publisher.Publish_Application_Message(state);
    return Results.Ok($"Sent {state} to {MqttSettings.ServoTopic}");
});

app.MapGet("/telemetry", async (IInfluxDBService influxDB) =>
    await influxDB.QueryDB());

app.Run();
