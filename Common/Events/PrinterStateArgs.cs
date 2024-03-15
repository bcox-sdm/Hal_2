using Essentium3D.Internal.Domain.Enums;

namespace Common.Events
{
    public partial class PrinterStateArgs : BaseArgs
    {
        public MainState PrinterState;
        public bool Completed = false;

        public PrinterStateArgs(MainState PrinterState)
        {
            this.PrinterState = PrinterState;
        }

        public override string Describe() { return $"PrinterState: {PrinterState}, Completed:{Completed}"; }
    }
}
