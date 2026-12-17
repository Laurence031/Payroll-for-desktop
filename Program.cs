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

            foreach (string name in new[]
            {
                "PAYROLL_API_BASE_URL",
                "PAYROLL_API_USERNAME",
                "PAYROLL_API_PASSWORD"
            })
            {
                if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(name)))
                {
                    string? value = configuration[name];
                    if (!string.IsNullOrWhiteSpace(value))
                        Environment.SetEnvironmentVariable(name, value);
                }
            }
        }
    }
}
