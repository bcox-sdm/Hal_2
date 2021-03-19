using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Domain;
using System;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i;

namespace Essentium3D.Agito.StateMachine.Process
{
    partial class PrintProcess
    {
        public void NonCriticalError() => Fire(MainTrigger.NonCriticalError);
        public void CriticalError() => Fire(MainTrigger.CriticalError);
        public void Abort()
        {
            Console.WriteLine("Abort");

            if (!Machine.IsInState(MainState.RECOVER) && CanFire(MainTrigger.CriticalError))
            {
                Fire(MainTrigger.CriticalError);
            }
            else if (Machine.IsInState(MainState.RECOVER))
            {
                Fire(MainTrigger.TurnOff);
            }
        }
        public void Cancel()
        {
            _product.IsPrintPaused = false;
            (_product as SingleHeadHSE)?.ResetProgress();
            _product.StopCNC();
            Stop();
            _product.CheckSystem();
        }
        public void Connect() => Fire(MainTrigger.Connect);
        public void Halt()
        {
            if (CanFire(MainTrigger.Halt))
            {
                Fire(MainTrigger.Halt);
            }
            else
            {
                _product.Halt();
            }
        }

        public void Home() => Fire(MainTrigger.Home);
        public void BedLevel() => Fire(MainTrigger.BedLevel);
        public void Start() => Fire(MainTrigger.Run);
        public void TurnOff() => Fire(MainTrigger.TurnOff);
        public void Jog(HSE_AxisID axisId, JogType jogType, Directions direction) {
            switch (jogType)
            {
                case JogType.DISTANCE:
                    Machine.Fire(JogDistTrigger, new Tuple<HSE_AxisID, Directions>(axisId, direction));
                    break;
                case JogType.VELOCITY:
                    Machine.Fire(JogVelTrigger, new Tuple<HSE_AxisID, Directions>(axisId, direction));
                    break;
            }
        }
        public void Park() => Fire(MainTrigger.Park);
    }
}
