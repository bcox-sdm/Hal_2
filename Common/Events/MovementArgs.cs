namespace Common.Events
{
    public class MovementArgs : BaseArgs
    {
        public AxisID AxisID;           // Axis to move
        public double Position;         // Displacement of move or absolute position to move to (mm)
        public bool IsPartCoordinates;  // If used with StartMove event: True if position in part coordinates (use Toolhead.Offset[AxisID] to correct to absolute machine coordinates)
                                        // If used with StartMoveRelative, not used.
        public double Speed;            // Velocity of move, mm/sec.  0 will move at default velocity

        public MovementArgs(AxisID _AxisID, double _Position, double _Velocity = 0, bool _IsPartCoordinates = false)
        {
            AxisID = _AxisID;
            Position = _Position;
            IsPartCoordinates = _IsPartCoordinates;
            Speed = _Velocity;
        }

        public override string Describe(string Preface = "") { return $"{Preface}Axis: {AxisID}, Position: {Position}, IsPartCoordinates: {IsPartCoordinates}, Speed: {Speed}"; }
    }
}
