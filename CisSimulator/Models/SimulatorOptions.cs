namespace CisSimulator.Models
{
    public class SimulatorOptions
    {
        public int UserCount { get; set; } = 1;
        public string ApiUrl { get; set; } = "http://localhost:5116";
        public string AuthUrl { get; set; } = "http://localhost:8080";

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
                            i++;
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
                else if ((args[i] == "--api-url" || args[i] == "-a"))
                {
                    if (i + 1 < args.Length)
                    {
                        options.ApiUrl = args[i + 1];
                        i++;
                    }
                    else
                    {
                        throw new ArgumentException("O argumento --api-url exige uma URL.");
                    }
                }
                else if ((args[i] == "--auth-url"))
                {
                    if (i + 1 < args.Length)
                    {
                        options.AuthUrl = args[i + 1];
                        i++;
                    }
                    else
                    {
                        throw new ArgumentException("O argumento --auth-url exige uma URL.");
                    }
                }
            }

            return options;
        }
    }
}
