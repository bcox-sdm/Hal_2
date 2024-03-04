using Common;
using Common.GatedEvents;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Microsoft.Extensions.DependencyInjection;
using Stateless;
using System;

using System.Collections.Generic;
using Essentium3D.Hse.Models;
using Common.Events;
using System.Linq;
using Essentium3D.Internal.Domain.Error;
using System.Threading.Tasks;
using Essentium3D.Internal.Domain.Interfaces.Service;
using CommonNet6.Models.Monitoring;
using Essentium3D.Hse.Enumerations;

namespace Essentium3D.Hse240.Services.EventProcessors
{
    public class AllEventsProcessor : DeviceBase, IDescribe
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IStateMachineIsolated _stateMachine;
        private readonly IObserver<StatusUpdate> _observableStatus;
        private readonly IHse240 _controller;
        private HseEventArgs _latchCriticalError;
        private readonly TokenHandler _cancellationTokenSource;
        public AllEventsProcessor(
               IServiceProvider serviceProvider,
               IStateMachineIsolated stateMachine,
               ObserversList observersList,
               IHse240 controller,
               TokenHandler cancellationTokenSource
              )
        {
            if (CommonEvents.HseEvent != null)                         // Will be null for unit tests
                GatedEventBase.Subscribe(CommonEvents.HseEvent, Process);
            if (CommonEvents.ResetEventLatch != null)
                GatedEventBase.Subscribe(CommonEvents.ResetEventLatch, ClearLatchedErrors);
            _stateMachine = stateMachine;
            _serviceProvider = serviceProvider;
            _observableStatus = observersList.GetObserver<StatusUpdate>();
            _controller = controller;
            _cancellationTokenSource = cancellationTokenSource;
        }


        public void ClearLatchedErrors(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            _latchCriticalError = null;
        }

        private List<ModelNames> AxesModels = new List<ModelNames>() { ModelNames.AxisX, ModelNames.AxisY, ModelNames.AxisZ, ModelNames.Extruder, ModelNames.Heater0, ModelNames.Heater1 };

        public void Process(IDescribe sender, GatedEventBase ThisEvent, HseEventArgs args)
        {
            #region Triage Event
            // Triage Rules, Use this section mainly to ignore events based on states and statuses, change priority and change the report to triaged
            // for taking action go to the process method of Critical and Non Critical
            lock (this)
            {
                // INFORMATION RULES
                if(args.Severity == ErrorSeverity.Information)
                {
                    // RULE: Ignore Axis critical errors converted to informational during initialization
                    if (AxesModels.Contains(args.Model) && AxisErrorCodes.CRITICAL_ERROR.HasFlag((AxisErrorCodes)args.ErrorCode) && _stateMachine.State <= MainState.ENABLING)
                        return;
                }

                // RESOLVED RULES:
                if (args.Severity == ErrorSeverity.ResolveError)    // Resolve error
                {
                    // RULE: If resolved and Hozzle relay during initialization ignore
                    if ((args.Model == ModelNames.ToolHead0 || args.Model== ModelNames.ToolHead1 ) && args.ErrorCode == (uint)HseEvents.HOZZLE_SAFETY_BOARD && _stateMachine.State < MainState.HOMING)
                    {
                        return;
                    }

                    // RULE: If Resolve level send directly to Triaged
                    CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.TriagedEvent, args));
                    return;
                }

                // RULE: convert critical errors to informational during initialization: Connection -> Enabling -> Commutating -> Homing
                if (args.Severity == ErrorSeverity.Critical)
                {
                    if (_stateMachine.State < MainState.HOMING)
                    {
                        //TODO: CreateSnapshot
                        args.Severity = ErrorSeverity.Information;
                        CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.TriagedEvent, args,
                                                       new TaskEvent<BaseArgs>(this, CommonEvents.ResetEventLatch)));
                        return;
                    }

                    // RULE: Latch critical errors to  avoid multiple change of screen, modify args and post or ignore event
                    if (_latchCriticalError != null)
                    {
                        return;                                     // swallow errors if already latched
                    }

                    _latchCriticalError = args;

                }

                // RULE: Ignore Hozzle safety if state during initialization
                if ((args.Model == ModelNames.ToolHead0 || args.Model == ModelNames.ToolHead1) && args.ErrorCode == (uint)HseEvents.HOZZLE_SAFETY_BOARD && _stateMachine.State < MainState.HOMING)
                {
                    return;
                }


            }

            #endregion

            #region Process Event
            // Process event automatically based on severity type
            string processorName = "Essentium3D.Hse240.Services.EventProcessors." + args.Severity.ToString() + "Processor";
            Type processorType = Type.GetType(processorName);

            if (processorType != null)
            {
                Task.Run(async () =>
                {
                    using (IServiceScope scope = _serviceProvider.CreateScope())
                    {
                        List<object> objectArgs = new List<object>();
                        var contructorInfo = processorType.GetConstructors().FirstOrDefault();
                        var parameters = contructorInfo.GetParameters();

                        foreach (var param in parameters)
                        {
                            objectArgs.Add(scope.ServiceProvider.GetRequiredService(param.ParameterType));
                        }

                        IEventProcessor objProcessor = (IEventProcessor)Activator.CreateInstance(processorType, objectArgs.ToArray());
                        await objProcessor.ProcessEvent(args);
                    }
                });
            }

            #endregion 
        }

        public string Describe(string Preface = "")
        {
            return $"{Preface}_CriticalEventProcessor_Triage";
        }
    }
}
