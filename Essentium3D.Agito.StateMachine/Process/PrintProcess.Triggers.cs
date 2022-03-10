using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.Agito.StateMachine.Extensions;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i;
using System;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Enumerations;

namespace Essentium3D.Agito.StateMachine.Process
{
    partial class PrintProcess
    {
        public void Abort()
        {
            Logger.WriteLine("Abort");

            ResetDoorOpenTask();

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
            _product.SetPrintPaused(false);
            (_product as HSE280iBase)?.ResetProgress();
            (_product as HSE280iBase)?.CloseGCodeStream();
            _product.StopCNC();
            Stop();
            _product.TopoEnable = TopoState.DisableHead;
            if (!(((_product as IHse280)?.IsSynchronized) ?? true))
            {
                Fire(MainTrigger.CriticalError);
            }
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
                _product.StopAll();
            }
        }

        public void Home() => Fire(MainTrigger.Home);
        public void BedLevel() => Fire(MainTrigger.BedLevel);
        public void Start() => Fire(MainTrigger.Run);
        public void TurnOff() => Fire(MainTrigger.TurnOff);
        public void Jog(HSE_AxisID axisId, JogType jogType, Directions direction)
        {
            switch (jogType)
            {
                case JogType.DISTANCE:
                    if (CanFire(MainTrigger.JogDist))
                    {
                        Machine.Fire(JogDistTrigger, new Tuple<HSE_AxisID, Directions>(axisId, direction));
                    }
                    break;
                case JogType.VELOCITY:
                    if (CanFire(MainTrigger.JogVel))
                    {
                        Machine.Fire(JogVelTrigger, new Tuple<HSE_AxisID, Directions>(axisId, direction));
                    }
                    break;
            }
        }
        public void Park() => Fire(MainTrigger.Park);
    }
}
