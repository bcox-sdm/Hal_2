using Essentium3D.Hse.Models.Agito;

namespace Essentium3D.Hse280.Models
{
    public partial class Hse280iProduct
    {
        public AgitoMainAxis X1 { get; set; }
        public AgitoMainAxis Y1 { get; set; }
        public AgitoExtruder E1 { get; set; }
        public AgitoHeater H1 { get; set; }
        public AgitoToolheadBase T1 { get; set; }


        public bool IsTouchActive => Messenger101.GetRegister<bool>(_currentToolhead.Reg_StartTouchRoutine.ToString());

        public bool IsCalibrationTouchActive => Messenger101.GetRegister<bool>(registers.Controller101.TOUCH_DONE_CAL);
    }
}
