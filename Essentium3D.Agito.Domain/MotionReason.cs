using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    public enum MotionReason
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
        Motion11 = 11

    }
}
