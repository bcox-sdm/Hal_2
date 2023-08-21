using Common.Events;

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
            this.Left = left;
        }

        public override string Describe(string Preface = "") { return Preface + $"AOI: T: {Top}, R: {Right}, B: {Bottom}, L: {Left}"; }
    }
}
