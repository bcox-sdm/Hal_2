
using Common.Events;
using Common.GatedEvents;

namespace CommonApp.Events
{
    public static class AppEvents
    {
        public static GatedEventWithArgs<IntArgs> ActiveToolHeadId;
        public static GatedEventWithArgs<IntArgs> ActiveToolHeadMode;
    }
}
