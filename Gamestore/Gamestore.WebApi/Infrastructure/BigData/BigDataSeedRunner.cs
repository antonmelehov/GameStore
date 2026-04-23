using Gamestore.Application.Features.BigData;

namespace Gamestore.WebApi.Infrastructure.BigData;

public static class BigDataSeedRunner
{
    private const string Command = "seed-bigdata";

    public static async Task<bool> TryRunAsync(WebApplication app, string[] args)
    {
        if (!args.Any(a => string.Equals(a, Command, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        if (!app.Environment.IsDevelopment())
        {
            Console.Error.WriteLine($"'{Command}' is allowed only in Development environment.");
            Environment.ExitCode = 2;
            return true;
        }

        if (args.Any(a => string.Equals(a, "--help", StringComparison.OrdinalIgnoreCase) ||
                          string.Equals(a, "-h", StringComparison.OrdinalIgnoreCase)))
        {
            PrintUsage();
            Environment.ExitCode = 0;
            return true;
        }

        var parsed = ParseArgs(args);

        using var scope = app.Services.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<IBigDataSeeder>();

        await seeder.SeedAsync(
            new BigDataSeedOptions(parsed.Count, parsed.BatchSize, parsed.DegreeOfParallelism),
            CancellationToken.None);

        Environment.ExitCode = 0;
        return true;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Big data seeding command:");
        Console.WriteLine("  dotnet run --project Gamestore.WebApi -- seed-bigdata [--count N] [--batch N] [--dop N]");
        Console.WriteLine();
        Console.WriteLine("Options:");
        Console.WriteLine("  --count, -c   number of games to generate (default 100000)");
        Console.WriteLine("  --batch, -b   batch size per insert (default 5000)");
        Console.WriteLine("  --dop         degree of parallelism for data generation (default 4)");
        Console.WriteLine();
        Console.WriteLine("Examples:");
        Console.WriteLine("  dotnet run --project Gamestore.WebApi -- seed-bigdata");
        Console.WriteLine("  dotnet run --project Gamestore.WebApi -- seed-bigdata --count 200000 --batch 10000 --dop 6");
    }

    private static SeedArgs ParseArgs(string[] args)
    {
        var count = GetIntArg(args, "--count", "-c") ?? 100_000;
        var batch = GetIntArg(args, "--batch", "-b") ?? 5_000;
        var dop = GetIntArg(args, "--dop") ?? 4;

        if (count <= 0)
        {
            count = 100_000;
        }

        if (batch <= 0)
        {
            batch = 5_000;
        }

        if (dop <= 0)
        {
            dop = 4;
        }

        return new SeedArgs(count, batch, dop);
    }

    private static int? GetIntArg(string[] args, params string[] names)
    {
        foreach (var name in names)
        {
            var eq = args.FirstOrDefault(a => a.StartsWith(name + "=", StringComparison.OrdinalIgnoreCase));
            if (eq is not null)
            {
                var value = eq[(name.Length + 1)..];
                if (int.TryParse(value, out var parsed))
                {
                    return parsed;
                }
            }

            for (var i = 0; i < args.Length - 1; i++)
            {
                if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(args[i + 1], out var parsed))
                {
                    return parsed;
                }
            }
        }

        return null;
    }

    private sealed record SeedArgs(int Count, int BatchSize, int DegreeOfParallelism);
}