using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System.ComponentModel;

var builder = Host.CreateApplicationBuilder(args);

// Al logning skal til stderr, ikke stdout (se forklaring nedenfor)
builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

builder.Services
    .AddMcpServer()                 // Lav en MCP-server
    .WithStdioServerTransport()     // Den taler via stdin/stdout
    .WithToolsFromAssembly();       // Find alle værktøjer i projektet automatisk

await builder.Build().RunAsync();

[McpServerToolType]
public static class HelloTool
{
    [McpServerTool, Description("Siger hej til en person. Brug den, når nogen vil hilses på.")]
    public static string SayHello(string name) => $"Hej {name}, velkommen til produktsøgningen!";
}