using Common.GatedEvents;

namespace Common.Events
{
    public class GantryMoveArgs : BaseArgs
    {
        public MovementArgs[] args = new MovementArgs[3];
        public GatedEventBase[] events = new GatedEventBase[3];

        public override string Describe(string Preface = "") { return $"{Preface}GantryMoveArgs"; }
    }
}
