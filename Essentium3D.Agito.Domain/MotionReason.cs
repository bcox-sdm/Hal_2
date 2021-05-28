using System.ComponentModel;

namespace Essentium3D.Agito.Domain
{
    public enum MotionReasonType
    {
        [Description("Current motion still not ended or Motion Ended normally")]
        Motion0 = 0,
        [Description("Motion ended due to Stop command")]
        Motion1 = 1,
        [Description("Motion ended due to Abort command")]
        Motion2 = 2,
        [Description("Motion ended due to StopRep command")]
        Motion3 = 3,
        [Description("Motion ended due to reverse limit switch detection")]
        Motion4 = 4,
        [Description("Motion ended due to forward limit switch detection")]
        Motion5 = 5,
        [Description("Motion ended due to reverse software limit")]
        Motion6 = 6,
        [Description("Motion ended due to forward software limit")]
        Motion7 = 7,
        [Description("Motion ended due to motor disable")]
        Motion8 = 8,
        [Description("Motion ended due to a StopECAM command (for ECAM motions only)")]
        Motion9 = 9,
        [Description("Motion ended due to a StopFIFO command (for FIFO motions only)")]
        Motion10 = 10,
        [Description("Motion ended due to detected index (for Jogging only)")]
        Motion11 = 11,
        [Description("Motion ended due to a StopCNCA command (for CNCA motions only)")]
        Motion12 = 12,
        [Description("Motion ended due to timeout at homing")]
        Motion13 = 13,
        [Description("Motion ended due to GoToCurrMode command")]
        Motion14 = 14,
        [Description("Motion ended due to hard stop at homing")]
        Motion15 = 15,
        [Description("Motion ended due to home switch change")]
        Motion16 = 16,
        [Description("Motion ended due to GoToForceMode command")]
        Motion17 = 17,
        [Description("Motion ended due to one member of CNCA went motor off")]
        Motion18 = 18,
        [Description("Motion ended due to one member of CNCA was stopped")]
        Motion19 = 19,
        [Description("Motion ended due to one member of CNCA was aborted")]
        Motion20 = 20,
        [Description("Motion ended due to stop by input signal")]
        Motion21 = 21,
        [Description("Motion ended due to abort by input signal")]
        Motion22 = 22,
        [Description("Motion ended due to one member of CNCA hit the forward/reverse limit switch detection")]
        Motion23 = 23,
        [Description("Motion ended due to one member of CNCA hit the forward/reverse software limit")]
        Motion24 = 24
    }
}
