using Microsoft.Extensions.Configuration;
using payrollfinals.Forms;

namespace payrollfinals
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ConfigurePayrollApi();

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }

        private static void ConfigurePayrollApi()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddUserSecrets(typeof(Program).Assembly, optional: true)
                .Build();
            Dictionary<string, string> dotEnv = ReadDotEnv();

            foreach (string name in new[]
            {
                "PAYROLL_API_BASE_URL",
                "PAYROLL_API_USERNAME",
                "PAYROLL_API_PASSWORD"
            })
            {
                if (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(name)))
                    continue;

                string? value = configuration[name];
                if (string.IsNullOrWhiteSpace(value))
                    dotEnv.TryGetValue(name, out value);

                if (!string.IsNullOrWhiteSpace(value))
                    Environment.SetEnvironmentVariable(name, value);
            }
        }

        private static Dictionary<string, string> ReadDotEnv()
        {
            string[] paths =
            {
                Path.Combine(Environment.CurrentDirectory, ".env"),
                Path.Combine(AppContext.BaseDirectory, ".env")
            };
            string? path = paths.FirstOrDefault(File.Exists);
            var values = new Dictionary<string, string>(StringComparer.Ordinal);

            if (path == null)
                return values;

            foreach (string rawLine in File.ReadLines(path))
            {
                string line = rawLine.Trim();
                if (line.Length == 0 || line.StartsWith('#'))
                    continue;

                if (line.StartsWith("export ", StringComparison.Ordinal))
                    line = line.Substring("export ".Length).TrimStart();

                int separator = line.IndexOf('=');
                if (separator <= 0)
                    continue;

                string name = line.Substring(0, separator).Trim();
                if (name is not ("PAYROLL_API_BASE_URL" or "PAYROLL_API_USERNAME" or "PAYROLL_API_PASSWORD"))
                    continue;

                string value = line.Substring(separator + 1).Trim();
                if (value.Length >= 2
                    && ((value[0] == '"' && value[value.Length - 1] == '"')
                        || (value[0] == '\'' && value[value.Length - 1] == '\'')))
                {
                    value = value.Substring(1, value.Length - 2);
                }

                values[name] = value;
            }

            return values;
        }
    }
}
