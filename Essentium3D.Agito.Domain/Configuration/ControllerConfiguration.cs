using System;

namespace Essentium3D.Agito.Domain.Configuration
{
    public class ControllerConfiguration
    {
        public int AllStatRefreshPeriod { get; set; }
        public int UploadRefreshPeriod { get; set; }
        public int DataLoggerGap { get; set; }
        public LoggerMode DataLoggerMode { get; set; }
        public bool? UseSingleAxesAllStat { get; set; }
        public bool[] UserProgramsEnabled { get; set; }
    }
}
