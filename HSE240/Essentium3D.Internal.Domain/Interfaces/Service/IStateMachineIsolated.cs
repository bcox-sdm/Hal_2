using Essentium3D.Internal.Domain.Enums;
using Stateless;

namespace Essentium3D.Internal.Domain.Interfaces.Service
{
    public interface IStateMachineIsolated
    {
        MainState State { get; }

        bool CanFire(MainTrigger trigger);
        void Fire(MainTrigger trigger);
        StateMachine<MainState, MainTrigger> StateMachine { get; set; }
    }
}