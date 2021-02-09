using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.AgitoController;
using Essentium3D.HAL.Builder.Interfaces;
using Stateless;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    public class PausingStateConfiguration : IStateConfiguration
    {
        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IProduct routines, StateMachine<MainState, MainTrigger> machine)
        {
            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.PAUSING)
                .SubstateOf(MainState.READY)
                .Permit(MainTrigger.CriticalError, MainState.RECOVER)
                .Permit(MainTrigger.NonCriticalError, MainState.READY)
                .Permit(MainTrigger.PauseDone, MainState.READY)
                .OnEntryFrom(MainTrigger.Pause, OnEntry)
                .OnExit(OnExit);
        }

        private static void OnEntry()
        {
            Logger.WriteLine("In Pausing OnEntry");

            //Logger.WriteLine($"Paused: {_product.ReportExtruderRegisters(0)}");
            //Logger.WriteLine($"Paused: {_product.ReportExtruderRegisters(1)}");
            _product.IsPrintPaused = true;
            _product.StopCNC();
            Task.Run(() =>
            {
                return SpinWait.SpinUntil(() => _product.ToolHeads.All(t => !t.IsInMotion), 5 * 1000);
            }).ContinueWith(timedOut =>
            {
                if (!timedOut.Result)
                {
                    Logger.WriteLine("Motion Wait TimedOut");
                }
                _product.PushPrintState();
                Logger.WriteLine("State Saved");

                _product.ToolHeads[0].Heater.SetTemp(_product.UserParameters.StanbyTemp_H0);
                _product.ToolHeads[1].Heater.SetTemp(_product.UserParameters.StanbyTemp_H1);

                _product.StopAll();

                _machine.Fire(MainTrigger.PauseDone);
            });
        }

        private static void OnExit()
        {
            Logger.WriteLine("In Pausing OnExit");
        }

    }
}
