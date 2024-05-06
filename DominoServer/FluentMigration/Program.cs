using FluentMigrator.Runner;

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

    private static ServiceProvider CreateServices()
    {
        return new ServiceCollection()
            .AddFluentMigratorCore()
            .ConfigureRunner(rb => rb
                .AddMySql8()
                //.WithGlobalConnectionString("Server=localhost;Port=6033;Database=db;Uid=user;Pwd=password;")
                .WithGlobalConnectionString("server=185.155.93.105;port=21000;user=admin;password=DoMiN2024B6;database=domino")
                .ScanIn(typeof(Program).Assembly).For.Migrations())
            .AddLogging(lb => lb.AddFluentMigratorConsole())
            .BuildServiceProvider(false);
    }
}