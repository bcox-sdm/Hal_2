using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public class IntOutArgs : BaseArgs, IDescribe
    {
        public int Value;                                           // Value of integer output  
        public bool ChangeCompleted;                                // True when output change completed.  False for request to change 

        /// <summary>
        /// Set integer output
        /// </summary>
        /// <param name="Value"> Value to assign to output</param>
        /// <param name="ChangeCompleted"> True if output change is completed, false for request to change</param>
        public IntOutArgs(int Value, bool ChangeCompleted = false) : base()
        {
            this.Value = Value;
            this.ChangeCompleted = ChangeCompleted;
        }

        public string Describe(string Preface = "")
        {
            return Preface + "IntOutArgs: Value=" + Value + ", Completed=" + ChangeCompleted;
        }
    }
}
