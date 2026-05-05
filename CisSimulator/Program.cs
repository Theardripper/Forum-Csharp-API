using CisSimulator.Models;
using CisSimulator.Services;

try
{
    var options = SimulatorOptions.Parse(args);
    var engine = new SimulatorEngine(options);
    await engine.RunAsync();
}
catch (ArgumentException ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\n  ERRO DE ARGUMENTO: {ex.Message}");
    Console.ResetColor();
    Console.WriteLine("  Uso: dotnet run -- --users <number> [--api-url <url>] [--auth-url <url>]");
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\n  ERRO CRÍTICO: {ex.Message}");
    Console.ResetColor();
}
