using FluentMigrator.Runner;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FluentMigration;

public class Program
{
    private static long MigrationTargetNumber { get; set; }

    public static void Main(string[] args)
    {
        using ServiceProvider serviceProvider = CreateServices();
        using IServiceScope scope = serviceProvider.CreateScope();
        var runner = serviceProvider.GetRequiredService<IMigrationRunner>();

        if (SpecificMigrationIsSet(args))
        {
            runner.MigrateDown(MigrationTargetNumber);
        }
        else
        {
            runner.MigrateUp();
        }
    }

    private static bool SpecificMigrationIsSet(string[] args)
    {
        if (args.Length == 0) return false;
        MigrationTargetNumber = long.Parse(args[0]);
        return true;
    }


    private static IConfiguration GetConfiguration() =>
        new ConfigurationBuilder()
                .AddUserSecrets<Web.Program>()
                .AddJsonFile("appsettings.json")
                .Build();

    private static ServiceProvider CreateServices()
    {
        var config = GetConfiguration();
        var connectionString = config["ConnStr"];

        return new ServiceCollection()
            .AddFluentMigratorCore()
            .ConfigureRunner(rb => rb
                .AddMySql8()
                .WithGlobalConnectionString(connectionString)
                .ScanIn(typeof(Program).Assembly).For.Migrations())
            .AddLogging(lb => lb.AddFluentMigratorConsole())
            .BuildServiceProvider(false);
    }
}