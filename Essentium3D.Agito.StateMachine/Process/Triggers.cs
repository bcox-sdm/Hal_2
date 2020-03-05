using Essentium3D.Agito.Domain;
using Essentium3D.AgitoController.Triggers;
using System;

namespace Essentium3D.Agito.StateMachine.Process
{
    partial class PrintProcess
    {
        public void NonCriticalError() => Fire(MainTrigger.NonCriticalError);
        public void CriticalError() => Fire(MainTrigger.CriticalError);
        public void Abort()
        {
            if (this.CurrentState == AgitoController.States.MainState.RECOVER)
                Fire(MainTrigger.TurnOff);
            else
                Fire(MainTrigger.CriticalError);
        }
        public void Cancel() => Fire(MainTrigger.Cancel);
        public void Connect() => Fire(MainTrigger.Connect);
        public void Halt()
        {
            // Fire(MainTrigger.Halt);
            _routines.Halt();
        }
        public void Homing() => Fire(MainTrigger.Home);
        public void Start() => Fire(MainTrigger.Run);
        public void TurningOff() => Fire(MainTrigger.TurnOff);
        public void Jog(string axisId, JogType jogType, Directions direction) {
            switch (jogType)
            {
                case JogType.DISTANCE:
                    Machine.Fire(JogDistTrigger, new Tuple<string, Directions>(axisId, direction));
                    break;
                case JogType.VELOCITY:
                    Machine.Fire(JogVelTrigger, new Tuple<string, Directions>(axisId, direction));
                    break;
                default:
                    break;
            }
            
        }
    }
}
