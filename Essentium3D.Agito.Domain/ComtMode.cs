using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    /// <summary>
    /// Commutation Mode
    /// </summary>
    public enum ComtMode
    {
        JUMP_TO_ZERO_PHASE = 0,
        ABS_ENC_W_PRE_OFFSET = 2,
        SPECIAL_ENC_W_HALL_ENC_SWITCH =3,
        ENC_W_HALL_ENCODER_SWTICH = 4
    }
}
