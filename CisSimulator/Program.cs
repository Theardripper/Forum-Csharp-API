using CisSimulator.Models;

var options = SimulatorOptions.Parse(args);

Console.WriteLine("------------------------------------------");
Console.WriteLine("   CIS Simulator - Início de Operação     ");
Console.WriteLine("------------------------------------------");
Console.WriteLine($"Simulando {options.UserCount} usuários...");
Console.WriteLine("Aguardando implementação da lógica de rede...");
Console.WriteLine("------------------------------------------");
