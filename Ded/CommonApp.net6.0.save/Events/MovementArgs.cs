using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public class MovementArgs : BaseArgs
    {
        public double Position;      // Displacement of move or absolute position to move to (mm)
        public bool IsRelativeMove; // Type of move

        public MovementArgs(double _Position, bool _IsRelativeMove)
        {
            Position = _Position;
            IsRelativeMove = _IsRelativeMove;
        }

        public override string Describe(string Preface = "") { return Preface + " Position: " + Position + ", IsRelativeMove:" + IsRelativeMove; }
    }
}
