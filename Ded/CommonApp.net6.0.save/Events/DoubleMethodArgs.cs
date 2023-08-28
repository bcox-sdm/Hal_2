using Common.Events;

namespace CommonApp
{
    public delegate void DoubleMethod(double DoubleProcessingMethod);

    /// <summary>
    /// Class to specifiy a method to call when the associated event is processed
    /// </summary>
    public class DoubleMethodArgs : BaseArgs
    {
        public DoubleMethod ThisDoubleMethod;

        public DoubleMethodArgs(DoubleMethod DoubleMethod)
        {
            this.ThisDoubleMethod = DoubleMethod;
        }

        public override string Describe(string Preface = "") { return Preface + "DoubleMethodArgs"; }
    }
}
