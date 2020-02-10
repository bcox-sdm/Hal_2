using Essentium3D.Agito.Domain;
using Essentium3D.AgitoController.Triggers;
using System;

namespace Essentium3D.Agito.StateMachine.Process
{
    partial class PrintProcess
    {
        public void NonCriticalError() => Fire(MainTrigger.NonCriticalError);
        public void CriticalError() => Fire(MainTrigger.CriticalError);
        public void Abort() => Fire(MainTrigger.Abort);
        public void Cancel() => Fire(MainTrigger.Cancel);
        public void Connect() => Fire(MainTrigger.Connect);
        public void Halt() => Fire(MainTrigger.Halt);
        public void Homing() => Fire(MainTrigger.Home);
        public void Pause() => Fire(MainTrigger.Pause);
        public void Resume() => Fire(MainTrigger.Resume);
        public void Start() => Fire(MainTrigger.Run);
        public void Stop() => Fire(MainTrigger.Stop);
        public void TurningOff() => Fire(MainTrigger.TurnOff);
        public void EJogDistance(Directions direction) =>
            Machine.Fire(JogDistTrigger, new Tuple<char, Directions>('E', direction));
        public void XJogDistance(Directions direction) =>
            Machine.Fire(JogDistTrigger, new Tuple<char, Directions>('X', direction));
        public void YJogDistance(Directions direction) =>
            Machine.Fire(JogDistTrigger, new Tuple<char, Directions>('Y', direction));
        public void ZJogDistance(Directions direction) =>
            Machine.Fire(JogDistTrigger, new Tuple<char, Directions>('Z', direction));
        public void XJogVelocity(Directions direction) =>
            Machine.Fire(JogVelTrigger, new Tuple<char, Directions>('X', direction));
        public void YJogVelocity(Directions direction) =>
            Machine.Fire(JogVelTrigger, new Tuple<char, Directions>('Y', direction));
        public void ZJogVelocity(Directions direction) =>
            Machine.Fire(JogVelTrigger, new Tuple<char, Directions>('Z', direction));
        public void EJogVelocity(Directions direction) =>
            Machine.Fire(JogVelTrigger, new Tuple<char, Directions>('E', direction));

    }
}
