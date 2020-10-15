using Essentium3D.Agito.Domain;
using Essentium3D.AgitoController.Triggers;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using System;
using System.Threading.Tasks;

namespace Essentium3D.Agito.StateMachine.Process
{
    partial class PrintProcess
    {
        public void NonCriticalError() => Fire(MainTrigger.NonCriticalError);
        public void CriticalError() => Fire(MainTrigger.CriticalError);
        public void Abort()
        {
            //_product.AbortAll();

            if (this.CurrentState == AgitoController.States.MainState.RECOVER)
                Fire(MainTrigger.TurnOff);
            else
                Fire(MainTrigger.CriticalError);
        }
        public void Cancel() => Fire(MainTrigger.Cancel);
        public void Connect() => Fire(MainTrigger.Connect);
        public void Halt() => Fire(MainTrigger.Halt);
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
                default:
                    break;
            }
            
        }
        public void Park() => Fire(MainTrigger.Park);
    }
}
