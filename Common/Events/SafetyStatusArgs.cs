using Common;

namespace Common.Events
{

    public partial class SafetyStatusArgs : BaseArgs
    {
        public override string Describe() { return $"SafetyStatus: {SafetyStatus}"; }
    }
}
