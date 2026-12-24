using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace Employee_Management_System.Services;

internal static class LocalSampleMySql
{
    public const int Port = 33307;

    public static async Task EnsureRunningAsync()
    {
        if (await IsListeningAsync()) return;

        var store = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Employee_System_Sample");
        var data = Path.Combine(store, "mysql");
        var mysqlBase = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            "MySQL", "MySQL Server 8.0");
        var executable = Path.Combine(mysqlBase, "bin", "mysqld.exe");
        if (!File.Exists(executable) || !Directory.Exists(Path.Combine(data, "mysql")))
            throw new InvalidOperationException("The local sample MySQL instance is not installed. See PRESENTATION.md.");

        // Match Start-Presentation.ps1. Never initialize a directory or start the regular MySQL service.
        var options = new ProcessStartInfo(executable) { CreateNoWindow = true, UseShellExecute = false };
        foreach (var argument in new[]
        {
            "--no-defaults", $"--basedir={mysqlBase}", $"--datadir={data}", "--mysqlx=OFF",
            "--skip-log-bin", "--bind-address=127.0.0.1", $"--port={Port}",
            $"--log-error={Path.Combine(store, "mysql-network.log")}"
        })
            options.ArgumentList.Add(argument);

        using var process = Process.Start(options)
            ?? throw new InvalidOperationException("Could not start the local sample MySQL process.");
        var stopwatch = Stopwatch.StartNew();
        while (stopwatch.Elapsed < TimeSpan.FromSeconds(20))
        {
            if (await IsListeningAsync()) return;
            await Task.Delay(250);
        }

        throw new InvalidOperationException(
            "The local sample MySQL server did not become ready. Check mysql-network.log in the local sample data folder.");
    }

    private static async Task<bool> IsListeningAsync()
    {
        using var client = new TcpClient(AddressFamily.InterNetwork);
        using var timeout = new CancellationTokenSource(TimeSpan.FromMilliseconds(500));
        try
        {
            await client.ConnectAsync(IPAddress.Loopback, Port, timeout.Token);
            return true;
        }
        catch (Exception ex) when (ex is SocketException or OperationCanceledException)
        {
            return false;
        }
    }
}
