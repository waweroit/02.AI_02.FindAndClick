using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace FindAndClick.Services
{
    public sealed class ScreenCaptureService
    {
        public (Bitmap Screenshot, Rectangle Bounds) CaptureVirtualScreen()
        {
            // TODO: If you need a pixel-perfect multi-monitor capture that includes all negative coordinates
            // and complex DPI layouts, replace the simple virtual screen capture below with a dedicated
            // per-monitor implementation. This version already uses the virtual desktop bounds.
            Rectangle bounds = SystemInformation.VirtualScreen;
            var bitmap = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format24bppRgb);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.CopyFromScreen(bounds.Left, bounds.Top, 0, 0, bounds.Size, CopyPixelOperation.SourceCopy);
            }

            return (bitmap, bounds);
        }
    }
}
