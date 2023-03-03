using Common.GatedEvents;

namespace Common.Events
{
    public class AOutArgs : BaseArgs, IDescribe
    {
        public double Value;                                        // Value of analog output  
        public bool ChangeCompleted;                                // True when output change completed.  False for request to change 

        /// <summary>
        /// Set Analog output
        /// </summary>
        /// <param name="Value"> Value to assign to analog output</param>
        /// <param name="ChangeCompleted"> True if output change is completed, false for request to change</param>
        public AOutArgs(double Value, bool ChangeCompleted=false)
        {
            this.Value = Value;
            this.ChangeCompleted = ChangeCompleted;
        }

        public string Describe(string Preface = "")
        {
            return Preface + "AOutArgs: Value=" + Value + ", Completed=" + ChangeCompleted;
        }
    }
}
