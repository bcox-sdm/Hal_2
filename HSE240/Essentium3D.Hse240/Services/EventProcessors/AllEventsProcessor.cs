using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Hse.Models;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Storage.Model.PrinterStatus;
using log4net;
using Microsoft.Extensions.DependencyInjection;
using Stateless;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;


namespace Essentium3D.Hse240.Services.EventProcessors
{
    public class AllEventsProcessor : ServiceValidator, IEventProcessor, IDescribe
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly StateMachine<MainState, MainTrigger> _stateMachine;
        private readonly IHse240 _controller;
        private readonly CancellationTokenSource _cancellationTokenSource;
        public AllEventsProcessor(
               IServiceProvider serviceProvider,
               StateMachine<MainState, MainTrigger> stateMachine,
               ObserversList observersList,
               IHse240 controller,
               IRepository<LastExecutedStatus> repository,
               CancellationTokenSource cancellationTokenSource
              ) : base(stateMachine, repository, observersList)
        {
            if (AppEvents.TriagedEvent != null)                         // Will be null for unit tests
                AppEvents.TriagedEvent.Event += TriagedEventHandler;

            _stateMachine = stateMachine;
            _serviceProvider = serviceProvider;
            _controller = controller;
            _cancellationTokenSource = cancellationTokenSource;
        }


        private List<uint> DirectToRecovery { get; set; } = new List<uint>() {
                                                                               (uint) HseEvents.USER_ABORT
                                                                             };

        public ILog log { get { return CommonEvents.log; } }

        private void GoToRecoveryState(HseEventArgs args)
        {
            if (!_stateMachine.CanFire(MainTrigger.GO_TO_RECOVERY))
                return;

            _controller.AbortAll();
            _controller.DisableAll();
            _cancellationTokenSource.Cancel();

            int CanisterIndex = 0;
            for (CanisterIndex = 0; CanisterIndex < 4; CanisterIndex++)
            {
                _controller.CanisterStop(CanisterIndex);
            }

            int prevState = (int)_stateMachine.State;

            TriggerState(MainTrigger.GO_TO_RECOVERY);
        }

        public Task ProcessEvent(HseEventArgs args)
        {
            return null;
        }

        public void TriagedEventHandler(IDescribe sender, GatedEventBase ThisEvent, HseEventArgs args)
        {
            if (args.Severity == ErrorSeverity.Critical && DirectToRecovery.Contains(args.ErrorCode))
            {
                GoToRecoveryState(args);
                var aux = args.Clone();
                aux.Severity = ErrorSeverity.Information;
                aux.Message = "Critical event received, going to recovery state";
                return;
            }

            string processorName = "Essentium3D.Hse240.Services.EventProcessors." + args.Severity.ToString() + "Processor";
            Type processorType = Type.GetType(processorName);

            if (processorType != null)
            {
                using (IServiceScope scope = _serviceProvider.CreateScope())
                {
                    List<object> objectArgs = new List<object>();
                    var contructorInfo = processorType.GetConstructor(BindingFlags.Instance | BindingFlags.Public, null, CallingConventions.Any, new Type[0], null);
                    var parameters = contructorInfo.GetParameters();

                    foreach (var param in parameters)
                    {
                        objectArgs.Add(_serviceProvider.GetRequiredService(param.ParameterType));
                    }

                    IEventProcessor objProcessor = (IEventProcessor)Activator.CreateInstance(processorType, objectArgs.ToArray());
                    objProcessor.ProcessEvent(args);
                }
            }
        }

        public string Describe(string Preface = "")
        {
            return $"{Preface}_CriticalEventProcessor_Triage";
        }
    }
}
