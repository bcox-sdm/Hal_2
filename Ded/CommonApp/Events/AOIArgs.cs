using Common.Events;
using System;

namespace CommonApp.Events
{
    public class AOIArgs : BaseArgs
    {
        public int Top;
        public int Right;
        public int Bottom;
        public int Left;

        public AOIArgs(int top, int right, int bottom, int left)
        {
            this.Top = top;
            this.Right = right;
            this.Bottom = bottom;
            Left = (int)Math.Ceiling(left / 2.0) * 2;               // Rounding up to the nearest multiple of 2 due to SDK requirements when handling 12-bit depths

        }

        public override string Describe(string Preface = "") { return Preface + $"AOI: T: {Top}, R: {Right}, B: {Bottom}, L: {Left}"; }
    }
}
