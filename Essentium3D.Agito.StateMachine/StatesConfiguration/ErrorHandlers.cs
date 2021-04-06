using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Stateless;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    internal class ErrorHandlers
    {
        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;
        private static Process.PrintProcess _printProcess;

        private static object _criticalLock = new object();
        private static object _nonCriticalLock = new object();

        public static void Configure(IProduct routines, StateMachine<MainState, MainTrigger> machine, Process.PrintProcess printProcess)
        {
            _product = routines;
            _machine = machine;
            _printProcess = printProcess;
        }

        public static void CriticalErrorHandler(object s, HAL_EventArgs e)
        {
            Console.WriteLine($"Critical Handler: {e.Event} {e.Location} {e.Message}");
            bool locked = false;
            try
            {
                Monitor.TryEnter(_criticalLock, ref locked);
                if (locked)
                {
                    _product.StopCNC();
                    _product.AbortAll();
                    if (!_machine.IsInState(MainState.RECOVER) && _machine.CanFire(MainTrigger.CriticalError))
                    {
                        _machine.Fire(MainTrigger.CriticalError);
                    }
                }
                else
                {
                    Logger.WriteLine("Attempted to double fire critical event");
                }
            }
            finally
            {
                if (locked)
                {
                    Monitor.Exit(_criticalLock);
                }
            }
        }

        public static void NonCriticalErrorHandler(object s, HAL_EventArgs e)
        {
            Console.WriteLine($"NonCritical Handler: {e.Event} {e.Location} {e.Message}");
            bool locked = false;
            try
            {
                Monitor.TryEnter(_nonCriticalLock, ref locked);
                if (locked)
                {
                    Logger.WriteLine("Fired non critical event");
                }
                else
                {
                    Logger.WriteLine("Attempted to double fire non critical event");
                }
            }
            finally
            {
                if (locked)
                {
                    Monitor.Exit(_nonCriticalLock);
                }
            }
        }
    }
}
