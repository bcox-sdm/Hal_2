using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Stateless;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Essentium3D.Hse240.StateMachine
{
    public class StateMachineIsolated : IStateMachineIsolated
    {
        private StateMachine<MainState, MainTrigger> _stateMachine;
        public StateMachineIsolated()
        {
            _stateMachine = SMHse240.Create();
        }

        public void Fire(MainTrigger trigger)
        {
            lock (_stateMachine)
            {
                _stateMachine.Fire(trigger);
            }
        }
        public bool CanFire(MainTrigger trigger)
        {
            lock (_stateMachine)
            {
                return _stateMachine.CanFire(trigger);
            }
        }


        public MainState State
        {
            get
            {
                lock (_stateMachine)
                {
                    return _stateMachine.State;
                }
            }
        }

        public StateMachine<MainState, MainTrigger> StateMachine { get { return _stateMachine; } set { _stateMachine = value; } }


    }
}
