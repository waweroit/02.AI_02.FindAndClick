using System;
using System.Runtime.InteropServices;

namespace FindAndClick.Services
{
    public sealed class MouseClickService
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetCursorPos(int X, int Y);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, UIntPtr dwExtraInfo);

        private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        private const uint MOUSEEVENTF_LEFTUP = 0x0004;

        public bool MoveTo(int x, int y)
        {
            return SetCursorPos(x, y);
        }

        public void LeftClick()
        {
            mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, UIntPtr.Zero);
            mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, UIntPtr.Zero);
        }

        public bool MoveAndLeftClick(int x, int y)
        {
            if (!MoveTo(x, y))
            {
                return false;
            }

            LeftClick();
            return true;
        }
    }
}
