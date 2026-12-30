using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container. some commentss
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/version", () => "3.0");
var db = NpgsqlDataSource.Create(app.Configuration.GetConnectionString("Db")!);

await using (var cmd = db.CreateCommand("CREATE TABLE IF NOT EXISTS tasks (id serial PRIMARY KEY, title text NOT NULL)"))
    await cmd.ExecuteNonQueryAsync();

app.MapGet("/tasks", async () =>
{
    var list = new List<string>();
    await using var cmd = db.CreateCommand("SELECT title FROM tasks ORDER BY id");
    await using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync()) list.Add(reader.GetString(0));
    return list;
});

app.MapPost("/tasks", async (NewTask task) =>
{
    if (!TaskRules.IsValidTitle(task.Title)) return Results.BadRequest("Title is required");
  
    await using var cmd = db.CreateCommand("INSERT INTO tasks (title) VALUES ($1)");
    cmd.Parameters.AddWithValue(task.Title);
    await cmd.ExecuteNonQueryAsync();
    return Results.Created("/tasks", task);
});


app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
record NewTask(string Title);
