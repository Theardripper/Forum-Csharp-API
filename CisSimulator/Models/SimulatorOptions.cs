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
                if ((args[i] == "--users" || args[i] == "-u") && i + 1 < args.Length)
                {
                    if (int.TryParse(args[i + 1], out int count))
                    {
                        options.UserCount = count;
                    }
                }
            }

            return options;
        }
    }
}
