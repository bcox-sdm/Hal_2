using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    public static class AuxiliaryConstants
    {
        public const int E_RATIO_MULTIPLIER = 100000;
        public const int K_VALUE_MULTIPLIER = 100000;
        public const int G28_FEEDRATE_XY_TEMPORARY_MM_S = 100;
        public const int G28_FEEDRATE_Z_TEMPORARY_MM_S = 10;
        public const int G28_FEEDRATE_E_TEMPORARY_MM_S = 10;
        public const int C_TO_MILLI_C_MULTIPLIER = 1000;
        public const double MILLI_C_TO_C_MULTIPLIER = 0.001;
        public const int ABOVE_TEMP_FLAG = 1;
        public const int BELOW_TEMP_FLAG = -1;
        public const int RESET_TEMP_FLAG = 0;
        public const int SEC_TO_MS = 1000;
        public const int BULK_MESSAGE_LIMIT = 60;
        public const int CNC_BUFFER_THRESHOLD = 100;
        public const int SEGMENT_OVERHEAD_SIZE = 3;
        public const int CONTROLLER_PERIOD = 65536;
        public const double MILLI_A_TO_A_MULTIPLIER = 0.001;
        public const int NUM_OF_THREADS = 8;
    }
}
