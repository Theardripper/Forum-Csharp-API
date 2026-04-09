namespace CisSimulator.Models
{
    public class SimulatorOptions
    {
        public int UserCount { get; set; } = 1;

        public static SimulatorOptions Parse(string[] args)
        {
            var options = new SimulatorOptions();

            for (int i = 0; i < args.Length; i++)
            {
                if ((args[i] == "--users" || args[i] == "-u"))
                {
                    if (i + 1 < args.Length)
                    {
                        if (int.TryParse(args[i + 1], out int count))
                        {
                            options.UserCount = count;
                            i++; // Pula o valor já processado
                        }
                        else
                        {
                            throw new ArgumentException("O número de usuários deve ser um valor inteiro válido.");
                        }
                    }
                    else
                    {
                        throw new ArgumentException("O argumento --users exige um valor numérico.");
                    }
                }
            }

            return options;
        }
    }
}
