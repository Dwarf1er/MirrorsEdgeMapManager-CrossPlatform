using Avalonia;
using Avalonia.Media;
using AvaloniaBitmap = Avalonia.Media.Imaging.Bitmap;

namespace System.Windows.Media.Imaging
{
    // Fork: WPF's BitmapImage, which upstream's view model decodes each map's preview into (see Compat/README.md).
    // It decodes into an Avalonia bitmap at EndInit and draws as one, so Image.Source binds to it directly.
    public sealed class BitmapImage : IImage
    {
        private AvaloniaBitmap? _bitmap;

        public Stream? StreamSource { get; set; }

        // Avalonia always decodes the whole stream at once, as WPF's OnLoad does.
        public BitmapCacheOption CacheOption { get; set; }

        public Size Size => _bitmap?.Size ?? default;

        public void BeginInit()
        {
        }

        public void EndInit()
        {
            if (StreamSource == null)
                throw new InvalidOperationException("BitmapImage needs a StreamSource before EndInit.");

            _bitmap = new AvaloniaBitmap(StreamSource);
        }

        // Avalonia bitmaps can already be shared across threads.
        public void Freeze()
        {
        }

        public void Draw(DrawingContext context, Rect sourceRect, Rect destRect)
        {
            if (_bitmap != null)
                context.DrawImage(_bitmap, sourceRect, destRect);
        }
    }

    public enum BitmapCacheOption
    {
        Default,
        OnDemand,
        OnLoad,
        None,
    }
}
