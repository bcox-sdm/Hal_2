using Common;

namespace Common.Events
{

    public partial class SafetyStatusArgs : BaseArgs
    {
        public override string Describe(string Preface = "") { return Preface + "SafetyStatus: " + SafetyStatus; }
    }
}
