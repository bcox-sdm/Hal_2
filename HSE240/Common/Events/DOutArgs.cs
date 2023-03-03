using Common.GatedEvents;

namespace Common.Events
{
    public class DOutArgs : BaseArgs, IDescribe
    {
        public bool On;                                             // True when output is on.  
        public bool ChangeCompleted;                                // True when output change completed.  False for request to change 

        /// <summary>
        /// Set Analog output
        /// </summary>
        /// <param name="On"> True if to turn output On, False otherwise</param>
        /// <param name="ChangeCompleted"> True if output change is completed, false for request to change</param>
        public DOutArgs(bool On, bool ChangeCompleted = false)
        {
            this.On = On;
            this.ChangeCompleted = ChangeCompleted;
        }

        public string Describe(string Preface = "")
        {
            return Preface + "DOutArgs: On=" + On + ", Completed=" + ChangeCompleted;
        }
    }
}
