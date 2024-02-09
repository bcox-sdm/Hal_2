using Common.Events;

namespace CommonApp.Events
{
    public class RecordVideoArgs : BaseArgs
    {
        public bool Automatic = false;
        public bool RecordingOn = false;

        public RecordVideoArgs(bool automatic, bool recordingOn)
        {
            Automatic = automatic;
            RecordingOn = recordingOn;
        }

        public override string Describe(string Preface = "") { return $"{Preface}Automatic: {Automatic}, RecordingOn: {RecordingOn}"; }
    }
}
