using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using Essentium3D.Agito.Domain;
using Essentium3D.Hardware.Models;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Storage.Model;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Services
{
    public class LightService
    {
        private readonly IHse240 _controller;
        private readonly IServiceProvider _serviceProvider;

        public LightService(IHse240 controller, IServiceProvider serviceProvider)
        {
            _controller = controller;

            GatedEventBase.Subscribe(CommonEvents.PwmLight1Enabled, LightOnOffHandler);
            _serviceProvider = serviceProvider;
        }

        private void LightOnOffHandler(IDescribe Sender, GatedEventBase Event, BoolArgs args)
        {
            try
            {
                if (!args.B) {
                    return ; 
                }
                using IServiceScope scope = _serviceProvider.CreateScope();

                IRepository<PrinterGeneralConfigurations> _ConfigurationService = scope.ServiceProvider.GetRequiredService<IRepository<PrinterGeneralConfigurations>>();
                var config = _ConfigurationService.All().FirstOrDefault();
                Task.Run(async () => {
                    await Task.Delay(config.TurnOffLightTime);
                    var Light1 = _controller.HardwareDevices.Single<PwmLight1>();
                    var Light2 = _controller.HardwareDevices.Single<PwmLight2>();
                    Light1.Enable = false;
                    Light2.Enable = false;

                });
                
                
            }
            catch (Exception ex)
            {

            }
        }
    }
}
