using Common.Events;
using Essentium3D.Internal.Domain.Enums;

namespace CommonApp.Events
{
    public class PrinterStateArgs : BaseArgs
    {
        public MainState PrinterState;

        public PrinterStateArgs(MainState PrinterState)
        {
            this.PrinterState = PrinterState;
        }

        public override string Describe(string Preface = "") { return Preface + "PrinterState: " + PrinterState; }
    }
}
