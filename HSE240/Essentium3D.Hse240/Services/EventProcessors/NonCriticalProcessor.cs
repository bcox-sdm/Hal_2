using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using CommonApp;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Microsoft.Extensions.DependencyInjection;
using Stateless;
using System.Threading;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Internal.Domain.Error;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Hse.Models;


namespace Essentium3D.Hse240.Services.EventProcessors
{
    internal class NonCriticalProcessor : IEventProcessor, IDescribe
    {

        private readonly IServiceProvider _serviceProvider;
        private readonly StateMachine<MainState, MainTrigger> _stateMachine;
        private readonly IObserver<StatusUpdate> _observableStatus;
        private readonly IHse240 _controller;
        private readonly TokenHandler _cancellationTokenSource;
      

        public NonCriticalProcessor(
               IServiceProvider serviceProvider,
               StateMachine<MainState, MainTrigger> stateMachine,
               ObserversList observersList,
               IHse240 controller,
               TokenHandler cancellationTokenSource
                         )
        {
            _stateMachine = stateMachine;
            _serviceProvider = serviceProvider;
            _observableStatus = observersList.GetObserver<StatusUpdate>();
            _controller = controller;
            _cancellationTokenSource = cancellationTokenSource;
        }

        
        public log4net.ILog log { get { return CommonEvents.log; } }

        public string Describe(string Preface = "")
        {
            return $"{Preface}_NonCriticalProcessor";
        }

        private List<uint> GoToPauseOnPrinting { get; set; } = new List<uint>() {
                                                            (uint) HseEvents.HOZZLE_SAFETY_BOARD ,
                                                            (uint) HseEvents.VACUUM_BED_PRESSURE ,
                                                            (uint) HseEvents.SOFTWARE_ERROR ,
                                                            (uint) HseEvents.USER_PROGRAM_ERROR ,
                                                            (uint) HseEvents.EXTRUDER_CURRENT_SATURATION ,
                                                            (uint) HseEvents.EXTRUDER_JAM_DETECTION ,
                                                            (uint) HseEvents.AMPLIFIER_OVERHEAT ,
                                                            (uint) HseEvents.AXES_CALIBRATION_ERROR ,
                                                            (uint) HseEvents.FILAMENT_RUNOUT ,
                                                            (uint) HseEvents.FILAMENT_LOAD_TIMEOUT ,
                                                            (uint) HseEvents.FILAMENT_UNLOAD_TIMEOUT ,
                                                            (uint) HseEvents.THERMAL_RUNAWAY ,
                                                            (uint) HseEvents.SMARTFEEDER_TORQUE_ERROR ,

        };

        public async Task ProcessEvent(HseEventArgs args)
        {
            if (_stateMachine.State == MainState.PRINTING && GoToPauseOnPrinting.Contains(args.ErrorCode))
            {
                using (IServiceScope scope = _serviceProvider.CreateScope())
                {
                    var _PrinteService = scope.ServiceProvider.GetRequiredService<IPrintService>();
                    await _PrinteService.Pause();
                    args.Severity = ErrorSeverity.Information;
                    CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.TriagedEvent, args));
                    return;
                }
            }

            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.TriagedEvent, args));
        }
    }
}
