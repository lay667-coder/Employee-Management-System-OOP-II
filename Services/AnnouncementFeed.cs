using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading.Channels;

namespace Employee_Management_System.Services;

public sealed class AnnouncementFeed
{
    private readonly ConcurrentDictionary<Channel<string>, int> listeners = new();

    public async IAsyncEnumerable<string> Listen(int employeeId,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var channel = Channel.CreateBounded<string>(1);
        listeners.TryAdd(channel, employeeId);
        try
        {
            // Refresh after connecting to cover messages sent during a reconnect.
            yield return "refresh";
            await foreach (var signal in channel.Reader.ReadAllAsync(cancellationToken))
                yield return signal;
        }
        finally
        {
            listeners.TryRemove(channel, out _);
        }
    }

    public void Publish(IEnumerable<int> employeeIds)
    {
        var recipients = employeeIds.ToHashSet();
        foreach (var (channel, employeeId) in listeners)
            if (recipients.Contains(employeeId)) channel.Writer.TryWrite("refresh");
    }
}
