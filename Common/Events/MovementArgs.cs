namespace Common.Events
{
    public class MovementArgs : BaseArgs
    {
        public AxisID AxisID;           // Axis to move
        public double Position;         // Displacement of move or absolute position to move to (mm)
        public bool IsRelativeMove;     // Type of move
        public double Speed;         // Velocity of move, mm/sec.  0 will move at default velocity

        public MovementArgs(AxisID _AxisID, double _Position, double _Velocity = 0, bool _IsRelativeMove = false)
        {
            AxisID = _AxisID;
            Position = _Position;
            IsRelativeMove = _IsRelativeMove;
            Speed = _Velocity;
        }

        public override string Describe(string Preface = "") { return $"{Preface}Axis: {AxisID}, Position: {Position}, IsRelativeMove: {IsRelativeMove}, Speed: {Speed}"; }
    }
}
