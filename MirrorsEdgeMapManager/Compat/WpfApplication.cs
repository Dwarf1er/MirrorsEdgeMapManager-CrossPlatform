namespace System.Windows
{
    // Fork: upstream's view model only reaches WPF's Application for its Dispatcher (see Compat/README.md).
    // Current is never null, so it also works in unit tests, where no Avalonia application runs and work runs inline.
    public sealed class Application
    {
        public static Application Current { get; } = new();

        public Threading.Dispatcher Dispatcher { get; } = new();
    }
}
