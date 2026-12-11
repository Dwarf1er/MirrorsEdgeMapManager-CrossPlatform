namespace MirrorsEdgeMapManager.Helpers
{
    // A launch failure whose message tells the player what to do, shown as is in upstream's launch error dialog.
    internal sealed class WineLaunchException : Exception
    {
        public WineLaunchException(string message) : base(message)
        {
        }

        public WineLaunchException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
