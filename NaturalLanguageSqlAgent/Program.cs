using NaturalLanguageSqlAgent.Application.Abstractions;
using NaturalLanguageSqlAgent.Application.Agent;
using NaturalLanguageSqlAgent.Infrastructure.AI.Ollama;
using NaturalLanguageSqlAgent.Infrastructure.Tools;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddHttpClient<IOllamaClient, OllamaClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:11434");
});
builder.Services.AddScoped<IAgentService, AgentService>();
builder.Services.AddScoped<CustomerTools>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
