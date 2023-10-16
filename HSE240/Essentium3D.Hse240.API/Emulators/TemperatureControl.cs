using Essentium3D.Hse240.API.gRPC;
using Google.Protobuf.WellKnownTypes;

namespace Essentium3D.Hse240.API.Emulators
{
    public class TemperatureControl
    {

        public TemperatureControl() {
            StartTemperature = 0;
            TargetTemperature = 0;
            IsEnable = false;
            StartTime= DateTime.Now;
        }
        public double StartTemperature { get; set; }
        private double _targetTemperature;
        public double TargetTemperature { get => _targetTemperature; set { SetTemp(); _targetTemperature = value; } }

        public DateTime StartTime { get; set; }

        private bool _isEnable; 
        public bool IsEnable { get => _isEnable ; set { SetTemp();  _isEnable = value;  }  }

        public double CurrentTem { get => IsEnable ? CalculateTemp(StartTemperature, TargetTemperature, DateTime.Now - StartTime) : CalculateTemp(StartTemperature, 0, DateTime.Now - StartTime); }


        private void SetTemp() {
            StartTemperature = CurrentTem;
            StartTime = DateTime.Now;
        }
        

        private double CalculateTemp(double StartTemp, double EndTemp, TimeSpan ElapsetTime) {
            TimeSpan MaxtimeElapsed = TimeSpan.FromMinutes(5);
            if (ElapsetTime > MaxtimeElapsed) {
                return EndTemp;
            }
            
            var m= (EndTemp-StartTemp)/(MaxtimeElapsed.TotalMilliseconds);
            return StartTemperature+ ( ElapsetTime.TotalMilliseconds * m);
        }
    }
}
