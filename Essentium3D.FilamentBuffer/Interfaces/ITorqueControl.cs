using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.SmartFeeder.Interfaces
{
    public interface ITorqueControl
    {
        double Ki { get; set; }
        double AntiWindupThreashold { get; set; }
        double[] TorqueSetPoint { get; set; }
        double MaxIntegral { get; set; }
        void ResetIntegral(int canisterNum);
        bool EnableDataLogger { get; set; }
        double TorquePreload { get; set; }
    }
}
