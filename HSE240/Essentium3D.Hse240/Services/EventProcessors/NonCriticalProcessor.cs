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
        private readonly IPrintService _PrinteService;

        public NonCriticalProcessor(
               IServiceProvider serviceProvider,
               StateMachine<MainState, MainTrigger> stateMachine,
               ObserversList observersList,
               IHse240 controller,
               TokenHandler cancellationTokenSource,
               IPrintService PrinteService
                         )
        {
            _stateMachine = stateMachine;
            _serviceProvider = serviceProvider;
            _observableStatus = observersList.GetObserver<StatusUpdate>();
            _controller = controller;
            _cancellationTokenSource = cancellationTokenSource;
            _PrinteService = PrinteService;
        }

        
        public log4net.ILog log { get { return CommonEvents.log; } }

        public string Describe(string Preface = "")
        {
            return $"{Preface}_NonCriticalProcessor";
        }

        public async Task ProcessEvent(HseEventArgs args)
        {
            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.TriagedEvent, args));
        }
    }
}
