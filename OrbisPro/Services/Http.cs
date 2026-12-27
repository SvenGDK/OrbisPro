using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using OrbisPro.Localization;
using OrbisPro.Updates;

namespace OrbisPro.Services;

/// <summary>Web access shared by all services.</summary>
internal static class Http
{
    /// <summary>For small answers. Downloads of files use <see cref="Downloads"/>, because they may take hours.</summary>
    public static HttpClient Client { get; } = Create(TimeSpan.FromSeconds(20));

    public static HttpClient Downloads { get; } = Create(Timeout.InfiniteTimeSpan);

    /// <summary>True for all errors that a missing or slow connection can cause.</summary>
    public static bool IsNetworkError(Exception e) =>
        e is HttpRequestException or TaskCanceledException { InnerException: TimeoutException } or TimeoutException or IOException or SocketException;

    /// <summary>True when the server refused the request, so another attempt would fail too.</summary>
    public static bool IsRefused(Exception e) =>
        e is HttpRequestException { StatusCode: >= HttpStatusCode.BadRequest and < HttpStatusCode.InternalServerError and not (HttpStatusCode.RequestTimeout or HttpStatusCode.TooManyRequests) };

    /// <summary>Reason of an error for the user.</summary>
    public static string Describe(Exception e) => e switch
    {
        HttpRequestException { StatusCode: { } status } => Loc.F("Task.ServerError", (int)status),
        HttpRequestException or HttpIOException or SocketException or IOException { InnerException: SocketException } => Loc.T("Task.NoConnection"),
        TaskCanceledException or TimeoutException => Loc.T("Task.NoAnswer"),
        _ => e.Message
    };

    private static HttpClient Create(TimeSpan timeout)
    {
        var handler = Connection.CreateHandler();
        handler.PooledConnectionLifetime = TimeSpan.FromMinutes(5);
        var client = new HttpClient(handler) { Timeout = timeout };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("OrbisPro");
        return client;
    }
}
