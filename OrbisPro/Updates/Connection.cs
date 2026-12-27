using System.IO;
using System.Net.Http;
using System.Net.Sockets;

namespace OrbisPro.Updates;

/// <summary>Opens the connections of all downloads.</summary>
internal static class Connection
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(15);

    /// <summary>
    /// Tries IPv6 and IPv4 at the same time. On PCs whose IPv6 does not work, .NET would wait for it until the time is over
    /// and never reach the server.
    /// </summary>
    public static SocketsHttpHandler CreateHandler() => new() { ConnectTimeout = Timeout, ConnectCallback = ConnectAsync };

    private static async ValueTask<Stream> ConnectAsync(SocketsHttpConnectionContext context, CancellationToken stop)
    {
        var finished = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var arguments = new SocketAsyncEventArgs { RemoteEndPoint = context.DnsEndPoint };
        arguments.Completed += (_, _) => finished.TrySetResult();
        if (!Socket.ConnectAsync(SocketType.Stream, ProtocolType.Tcp, arguments, ConnectAlgorithm.Parallel))
            finished.TrySetResult();

        await using (stop.Register(() => Socket.CancelConnectAsync(arguments)))
            await finished.Task;

        // The connection can still succeed at the moment of the cancellation.
        if (stop.IsCancellationRequested)
            arguments.ConnectSocket?.Dispose();
        stop.ThrowIfCancellationRequested();

        if (arguments is not { SocketError: SocketError.Success, ConnectSocket: { } socket })
            throw new SocketException((int)arguments.SocketError);

        socket.NoDelay = true;
        return new NetworkStream(socket, ownsSocket: true);
    }
}
