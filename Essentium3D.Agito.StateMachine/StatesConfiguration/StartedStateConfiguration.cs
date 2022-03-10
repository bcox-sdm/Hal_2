using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.Agito.StateMachine.Extensions;
using Essentium3D.AgitoController;
using Essentium3D.HAL.Builder.Interfaces;
using Stateless;
using System;
using System.Linq;
using System.Threading;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i;
using Essentium3D.HAL.Builder.Enumerations;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    public class StartedStateConfiguration : IStateConfiguration
    {
        private static IHseBase _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static bool StartupComplete = false;

        public static void Configure(IHseBase routines, StateMachine<MainState, MainTrigger> machine)
        {
            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.STARTED)
                .Permit(MainTrigger.Home, MainState.STARTED_HOMING)
                .Permit(MainTrigger.CriticalError, MainState.RECOVER)
                .Permit(MainTrigger.JogDist, MainState.JOGGING_DIST_STARTED)
                .Permit(MainTrigger.JogVel, MainState.JOGGING_VEL_STARTED)
                .Permit(MainTrigger.TurnOff, MainState.OFF)
                .OnEntry(OnEntry)
                .OnExit(OnExit);
        }

        private static void OnEntry()
        {
            StartupComplete = false;
            Logger.WriteLine("In Started OnEntry");

            try
            {
                _product.PrepareMachine();
                _product.CheckSystem();
                _product.ResetLatchedErrors();

                // set regular position error limit
                _product.ToolHeads.ForEach(t => t.Extruder.SetMaxPositionError(t.MaxExtruderErrorMMDefault));

                Thread.Sleep(500);

                _product.SetPrintPaused(false);
                
                // Setup topo
                _product.ToolHeads.ForEach(t => (_product as HSE280iBase)?.TopoDataWrite((int)t.ID));
                _product.TopoEnable = TopoState.DisableHead;

                _product.ToolHeads[0].Heater.Disable();
                _product.ToolHeads[1].Heater.Disable();
                _product.ToolHeads[0].Heater.SetTemp(0);
                _product.ToolHeads[1].Heater.SetTemp(0);
                StartupComplete = true;
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"{ex} {ex.StackTrace}");
                _machine.Fire(MainTrigger.CriticalError);
            }
        }

        private static void OnExit()
        {
            Logger.WriteLine("In Connect OnExit");
        }

    }
}