using System.Collections.Concurrent;

namespace OrbisPro.Core;

/// <summary>
/// Runs functions of the Windows shell on one thread of the type they need. On the threads of the thread pool they
/// fail now and then.
/// </summary>
internal static class ShellThread
{
    private static readonly BlockingCollection<Action> Work = Start();

    /// <summary>Waits for the result. Must not be called on the interface thread.</summary>
    public static T Run<T>(Func<T> function)
    {
        var result = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        Work.Add(() =>
        {
            try
            {
                result.SetResult(function());
            }
            catch (Exception e)
            {
                result.SetException(e);
            }
        });
        return result.Task.GetAwaiter().GetResult();
    }

    private static BlockingCollection<Action> Start()
    {
        var work = new BlockingCollection<Action>();
        var thread = new Thread(() =>
        {
            foreach (var action in work.GetConsumingEnumerable())
                action();
        }) { IsBackground = true, Name = "Windows shell" };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return work;
    }
}
