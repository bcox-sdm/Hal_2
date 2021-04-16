using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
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
                .Permit(MainTrigger.PauseDone, MainState.STANDBY)
                .OnEntryFrom(MainTrigger.Pause, OnEntry)
                .OnExit(OnExit);
        }

        private static void OnEntry()
        {
            Logger.WriteLine("In Pausing OnEntry");

            _product.IsPrintPaused = true;
            _product.StopCNC();

            Task.Run(Pause);
        }

        private static void Pause()
        {
            //_product.ToolHeads[0].Extruder.Reset();
            //_product.ToolHeads[1].Extruder.Reset();

            bool timedOut = SpinWait.SpinUntil(() => _product.ToolHeads.All(t => !t.IsInMotion), 5 * 1000);
            if (!timedOut)
            {
                Logger.WriteLine("Motion Wait TimedOut");
            }

            _product.PushPrintState();
            Logger.WriteLine("State Saved");
            
            _product.StopAll();
            
            // Park everything after pausing print
            
            double parkZSpeed = _product.ToolHeads[0].ParkParameters[ParkOptions.Purge][(int)ParkArgs.ZSpeed];

            _product.CurrentToolHead.Z.MoveRelative(Directions.POSITIVE, _product.CurrentToolHead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.Z], parkZSpeed);

            SpinWait.SpinUntil(() => !_product.CurrentToolHead.Z.IsInMotion, 10 * 1000);

            foreach (IToolHeadHSE t in _product.ToolHeads)
            {
                double parkXYSpeed = t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.XYSpeed];
                double parkESpeed = t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.ESpeed];
                t.X.MoveAbsolute(t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.X], parkXYSpeed);
                t.Y.MoveAbsolute(t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.Y], parkXYSpeed);
                //t.Extruder.MoveRelative(Directions.POSITIVE, t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.E], parkESpeed);
            }

            SpinWait.SpinUntil(() => _product.ToolHeads.All(t => !t.IsInMotion), 60 * 1000);


            // Lower temps last so we don't cool down then drag the print with a stuck hozzle
            _product.ToolHeads[0].Heater.SetTemp(_product.UserParameters.StanbyTemp_H0);
            _product.ToolHeads[1].Heater.SetTemp(_product.UserParameters.StanbyTemp_H1);

            //_product.ToolHeads[0].Extruder.Reset();
            //_product.ToolHeads[1].Extruder.Reset();

            _machine.Fire(MainTrigger.PauseDone);
        }

        private static void OnExit()
        {
            Logger.WriteLine("In Pausing OnExit");
        }

    }
}
