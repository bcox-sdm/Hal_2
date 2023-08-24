using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Common.GatedEvents
{
    public interface IEventStatsViewer
    {
        int CurrentInQueue { get; set; }
        double AverageInQueue { get; set; }
        int MaximumInQueue { get; set; }
        int LastWaitTime { get; set; }
        double AverageWaitTime { get; set; }
        int MaximumWaitTime { get; set; }
        ThreadState[] ThreadStates { get; set; }
        int Threads { get; set; }
    }
}

