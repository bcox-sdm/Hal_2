using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.GatedEvents
{
    public class GatedEvent : GatedEventWithArgs<EventArgs>
    {
        public GatedEvent(string Name, bool ProcessOnUIThread) : base(Name, ProcessOnUIThread) { }
        public GatedEvent(string Name) : base(Name, false) {}
    }
}
