using System.Collections.Generic;
using Common.GatedEvents;

namespace Common.Events
{
    public class ErrorListUpdateArgs : BaseArgs, IDescribe
    {
        public int Sequence;                                        // Incrementing sequence number to make sure that we make the list data is the most current
                                                                    // Set to -1 before int rolls over to reset
        public List<ErrorEventArgs> ErrorList;                      // Current list of errors

        public ErrorListUpdateArgs(int Sequence, List<ErrorEventArgs> ErrorList)
        {
            this.Sequence = Sequence;
            this.ErrorList = ErrorList;
        }

        public string Describe(string Preface="")
        {
            string s = Preface + "ErrorListUpdateArgs: Sequence=" + Sequence + ", Args: " + ErrorList;
            return s;
        }
    }
}
