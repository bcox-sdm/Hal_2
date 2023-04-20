using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public enum NamedLocations { LeftOverflow, LeftPark, LeftMotor, Center, RightMotor, RightPark, RightFeed, RightOverflow, Unknown, LeftFeed };

    public class NamedMoveArgs : BaseArgs, IDescribe
    {
        public NamedLocations Location;       // Location to move to
        public bool MoveCompleted;

        public NamedMoveArgs(NamedLocations Location, bool MoveCompleted = false)
        {
            this.Location = Location;
            this.MoveCompleted = MoveCompleted;
        }

        public string Describe(string Preface = "") { return Preface + "Location: " + Location + ", Completed: " + MoveCompleted; }
    }
}
