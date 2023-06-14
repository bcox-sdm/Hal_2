using Common.GatedEvents;
using CommonApp.Events;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Services
{
    public class VacuumService
    {
        private readonly IHse240 _controller;
        private readonly IServiceProvider _serviceProvider;

        public VacuumService(IHse240 controller, IServiceProvider serviceProvider)
        {
            _controller = controller;

            if (AppEvents.PrinterState != null)                         // Will be null for unit tests
                AppEvents.PrinterState.Event += PrinterStateHandler;
            _serviceProvider = serviceProvider;
        }

        private void PrinterStateHandler(IDescribe Sender, GatedEventBase ThisEvent, PrinterStateArgs Args)
        {
            try
            {
                IVacuumBedPWM vacuumBed = _controller as IVacuumBedPWM;
                using IServiceScope scope = _serviceProvider.CreateScope();
                IMaterialConfigurationService _materialConfigurationService = scope.ServiceProvider.GetRequiredService<IMaterialConfigurationService>();
                switch (Args.PrinterState)
                {
                    case Internal.Domain.Enums.MainState.CONNECTING:
                    case Internal.Domain.Enums.MainState.DISCONNECTED:
                    case Internal.Domain.Enums.MainState.INITIALIZING:
                        vacuumBed.VacuumBedSetEnable(false);
                        break;

                    case Internal.Domain.Enums.MainState.SHUTTING_DOWN:
                        vacuumBed.VacuumBedSetEnable(false);
                        break;
                    case Internal.Domain.Enums.MainState.CALIBRATING:
                    case Internal.Domain.Enums.MainState.PRINTING:
                        vacuumBed.VacuumBedSetEnable(true);
                        var duty =  _materialConfigurationService.GetValueOnToCanister0("VacuumPrintingTime");
                        vacuumBed.VacuumBedSetDutyCycle(duty);
                        break;

                    default:
                        vacuumBed.VacuumBedSetEnable(true);
                        var dutyIdle =  _materialConfigurationService.GetValueOnToCanister0("VacuumIdleTime");
                        vacuumBed.VacuumBedSetDutyCycle(dutyIdle);
                        break;
                }
            }
            catch (Exception ex) { 
            
            }
        }
    }
}
