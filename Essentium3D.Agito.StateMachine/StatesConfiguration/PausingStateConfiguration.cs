using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.Extensions;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.AgitoController;
using Essentium3D.HAL.Builder.Interfaces;
using Stateless;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    public class PausingStateConfiguration : IStateConfiguration
    {
        private static IHseBase _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IHseBase routines, StateMachine<MainState, MainTrigger> machine)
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

            _product.SetPrintPaused(true);
            _product.StopCNC();

            Task.Run(Pause);
        }

        private static void Pause()
        {
            bool timedOut = SpinWait.SpinUntil(() => _product.ToolHeads.All(t => !t.IsInMotion), 30 * 1000);

            if (_product is IAgitoProductHse)
            {
                (_product as IAgitoProductHse).PushPrintState();
            }
            else
            {
                throw new Exception("Failed to pause. Product is not an Agito Product.");
            }

            Logger.WriteLine("State Saved");

            // Some sleeps around the stop to settle the motors

            Thread.Sleep(500);

            _product.StopAll();

            if (!timedOut)
            {
                Logger.WriteLine("Motion Wait TimedOut");
                _product.AbortCNC();
            }

            Thread.Sleep(500);

            Logger.WriteLine($"Paused on: {_product.ReportPrintProgress()}");

            // Park everything after pausing print

            SpinWait.SpinUntil(() => !_product.CurrentToolHead.Z.IsInMotion, 10 * 1000);

            double parkZSpeed = _product.ToolHeads[0].ParkParameters[ParkOptions.Purge][(int)ParkArgs.ZSpeed];

            double parkZRelativeMove = _product.ToolHeads[0].ParkParameters[ParkOptions.Purge][(int)ParkArgs.Z] < 5.0 ? 5.0 : _product.ToolHeads[0].ParkParameters[ParkOptions.Purge][(int)ParkArgs.Z];

            _product.ToolHeads[0].Z.MoveRelative(Directions.POSITIVE, parkZRelativeMove, parkZSpeed);

            SpinWait.SpinUntil(() => !_product.ToolHeads[0].Z.IsInMotion, 10 * 1000);

            // Sleep here to settle Z axis if we do a small motion

            Thread.Sleep(500);

            _product.ToolHeads.ForEach(t => t.X.MoveAbsolute(
                t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.X],
                t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.XYSpeed]));

            SpinWait.SpinUntil(() => _product.ToolHeads.All(t => !t.IsInMotion), 60 * 1000);

            Thread.Sleep(500);

            _product.ToolHeads.ForEach(t => t.Y.MoveAbsolute(
                t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.Y],
                t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.XYSpeed]));

            SpinWait.SpinUntil(() => _product.ToolHeads.All(t => !t.IsInMotion), 60 * 1000);

            Thread.Sleep(500);

            // Lower temps last so we don't cool down then drag the print with a stuck hozzleforeach (IToolHeadHSE toolHead in _product.ToolHeads)
            foreach (var toolHead in _product.ToolHeads)
            {
                toolHead.Heater.SetTemp(_product.UserSettings.ToolheadStandbyTemps[(int)toolHead.ID]);
            }

            _machine.Fire(MainTrigger.PauseDone);
        }

        private static void OnExit()
        {
            Logger.WriteLine("In Pausing OnExit");
        }

    }
}
