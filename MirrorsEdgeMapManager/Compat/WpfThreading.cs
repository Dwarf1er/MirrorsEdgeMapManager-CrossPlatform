using MirrorsEdgeMapManager.Helpers;

namespace System.Windows.Threading
{
    // Fork: WPF's dispatcher on top of Avalonia's UI thread (see Compat/README.md).
    // Without a running Avalonia application, such as in unit tests, work runs inline on the calling thread, as UiThread does.
    public sealed class Dispatcher
    {
        public bool CheckAccess() => UiThread.CheckAccess();

        public void Invoke(Action callback) => UiThread.Invoke(callback);

        public TResult Invoke<TResult>(Func<TResult> callback) => UiThread.Invoke(callback);
    }
}
