using Common.Events;
using Common.GatedEvents;
using Essentium3D.Hardware.Models;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Essentium3D.Hse240.Services
{
    public class StateLightsService
    {
        private readonly IHse240 _controller;
        private readonly IServiceProvider _serviceProvider;

        public StateLightsService(IHse240 controller, IServiceProvider serviceProvider)
        {
            _controller = controller;

            GatedEventBase.Subscribe(CommonEvents.PrinterState, PrinterStateHandler);
            _serviceProvider = serviceProvider;
        }

        private void PrinterStateHandler(IDescribe Sender, GatedEventBase ThisEvent, PrinterStateArgs Args)
        {
            try
            {

                var redLight    = _controller.HardwareDevices.Single<RedBuildVolumeLight>();
                var yellowLight = _controller.HardwareDevices.Single<YellowBuildVolumeLight>();
                var greenLight  = _controller.HardwareDevices.Single<GreenBuildVolumeLight>();
                switch (Args.PrinterState)
                {
                    case Internal.Domain.Enums.MainState.RECOVERING:
                    case Internal.Domain.Enums.MainState.RECOVERING_RUNOUT:
                        redLight.SetState(Support.Enumerations.DigitalState.High);
                        yellowLight.SetState(Support.Enumerations.DigitalState.Low);
                        greenLight.SetState(Support.Enumerations.DigitalState.Low);
                        break;
                    case Internal.Domain.Enums.MainState.PREPARE_TO_PRINTING:
                    case Internal.Domain.Enums.MainState.PRINTING:
                        redLight.SetState(Support.Enumerations.DigitalState.Low);
                        yellowLight.SetState(Support.Enumerations.DigitalState.Low);
                        greenLight.SetState(Support.Enumerations.DigitalState.High);
                        break;
                    default:
                        redLight.SetState(Support.Enumerations.DigitalState.Low);
                        yellowLight.SetState(Support.Enumerations.DigitalState.High);
                        greenLight.SetState(Support.Enumerations.DigitalState.Low);
                        break;
                }
            }
            catch (Exception ex) { 
            
            }
        }
    }
}
