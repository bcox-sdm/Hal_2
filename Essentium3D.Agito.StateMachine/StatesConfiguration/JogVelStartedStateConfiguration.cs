using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.Extensions;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse280.Interfaces;
using Essentium3D.Hse280.Settings;
using Stateless;

using System;
using System.Threading;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    class JogVelStartedStateConfiguration
    {
        private static IHseBase _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        private static HSE_AxisID _axisId;
        private static Directions _direction;

        public static void Configure(IHseBase routines, StateMachine<MainState, MainTrigger> machine,
            StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<HSE_AxisID, Directions>> jogVelTrigger)
        {
            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.JOGGING_VEL_STARTED)
                .SubstateOf(MainState.STARTED)
                .Permit(MainTrigger.Halt, MainState.STARTED)
                .Permit(MainTrigger.NonCriticalError, MainState.STARTED) // User HME, Software limits and end routine.
                .Permit(MainTrigger.CriticalError, MainState.RECOVER) // User HME, Software limits and end routine.
                .OnEntryFrom(jogVelTrigger, OnEntry)
                .OnExit(OnExit);
        }

        private static void OnEntry(Tuple<HSE_AxisID, Directions> jogCommand)
        {
            Logger.WriteLine("In JogVel OnEntry");

            _axisId = jogCommand.Item1;
            _direction = jogCommand.Item2;

            try
            {
                if (!_product.IsSynchronized())
                {
                    Logger.WriteLine("Can't jog, axes not synced");
                    if (!_machine.IsInState(MainState.RECOVER) && _machine.CanFire(MainTrigger.CriticalError))
                    {
                        _machine.Fire(MainTrigger.CriticalError);
                    }
                    return;
                }

                _product.Jog(_axisId, JogType.VELOCITY, _direction);
                //Wait for the messages to be received
                Thread.Sleep(50);
            }
            catch (Exception ex)
            {
                Logger.WriteLine("Error JogVel State OnEntry");
                _product.StopAll();
                _machine.Fire(MainTrigger.CriticalError);
            }
        }

        private static void OnExit()
        {
            Logger.WriteLine("In JogVel OnExit");

            _product.StopAll();

            Thread.Sleep(100);

            if (_product is IHse280)
            {
                _product.ToolHeads[0].X.SetPositionLimits(_product.ToolHeads[0].X.MinPositionLimit, _product.ToolHeads[1].X.Position - (_product.CncSettings as CncSettings280).ToolHeadSafeDistance);
                _product.ToolHeads[1].X.SetPositionLimits(_product.ToolHeads[0].X.Position + (_product.CncSettings as CncSettings280).ToolHeadSafeDistance, _product.ToolHeads[1].X.MaxPositionLimit);
            }
            else if (_product is IHse240)
            {
                _product.ToolHeads[0].X.SetPositionLimits(_product.ToolHeads[0].X.MinPositionLimit, _product.ToolHeads[1].X.Position);
                _product.ToolHeads[1].X.SetPositionLimits(_product.ToolHeads[0].X.Position , _product.ToolHeads[1].X.MaxPositionLimit);
            }
            else
            {
                throw new Exception($@"Encountered unsupported product {_product}");
            }
        }
    }
}
