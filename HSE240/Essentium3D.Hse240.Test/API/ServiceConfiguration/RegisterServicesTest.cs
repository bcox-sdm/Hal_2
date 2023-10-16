using CommonApp.Events;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.API;
using Essentium3D.Hse240.API.Services;
using Essentium3D.Hse240.Interfaces;
using HSe240Service = Essentium3D.Hse240.Services;
using Essentium3D.Hse240.Services.EventProcessors;
using Essentium3D.Internal.Domain.Interfaces.Service;
using FluentAssertions;
using Microsoft.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Moq;
using Realms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Storage.Context;

namespace Essentium3D.Hse240.Test.API.ServiceConfiguration
{
    public class RegisterServicesTest
    {
        private readonly IHost _host;
        public RegisterServicesTest()
        {

            var builder = InitialConfiguration.GetBuilder(null);

            var mockIProduc = new Mock<IProduct>();
            var mockIWorkflowFlags = mockIProduc.As<IWorkflowFlags>();
            var mockIHse240 = mockIProduc.As<IHse240>();
            var descriptor = new ServiceDescriptor(typeof(IProduct), mockIProduc.Object);
            builder.Services.Replace(descriptor);

            //CommonEvents.HseEventCritical = new HseEventArgs("");

            builder.Services.AddScoped<GeneralService>();
            builder.Services.AddScoped<MaintenanceService>();
            builder.Services.AddScoped<PrintService>();
            builder.Services.AddScoped<StartupService>();
            builder.Services.AddScoped<MaterialManagmentService>();
            builder.Services.AddScoped<RecoveryService>();
            builder.Services.AddScoped<AllEventsProcessor>();
            


            _host = InitialConfiguration.GetHost(null, builder);
            
        }

        [Fact]
        public void ShouldRegisterDataBase()
        {
            //Arrange 


            //Act 
            var obj = _host.Services.GetRequiredService<PrinterDBContext>();

            //Assert
            obj.Should().NotBeNull();

        }


        [Fact]
        public void ShouldGenerateIPrinterStartupService()
        {
            //Arrange 


            //Act 
            var obj = _host.Services.GetRequiredService<IPrinterStartupService>();

            //Assert
            obj.Should().NotBeNull();

        }

        [Fact]
        public void ShouldGenerateIMaintenanceService()
        {
            //Arrange 


            //Act 
            var obj = _host.Services.GetRequiredService<IMaintenanceService>();

            //Assert
            obj.Should().NotBeNull();

        }

        [Fact]
        public void ShouldGenerateIPrintService()
        {
            //Arrange 


            //Act 
            var obj = _host.Services.GetRequiredService<IPrintService>();

            //Assert
            obj.Should().NotBeNull();

        }

        [Fact]
        public void ShouldGenerateGeneralService()
        {
            //Arrange 


            //Act 
            var obj = _host.Services.GetRequiredService<GeneralService>();

            //Assert
            obj.Should().NotBeNull();

        }

        [Fact]
        public void ShouldGenerateMaintenanceService()
        {
            //Arrange 


            //Act 
            var obj = _host.Services.GetRequiredService<MaintenanceService>();

            //Assert
            obj.Should().NotBeNull();

        }

        [Fact]
        public void ShouldGeneratePrintService()
        {
            //Arrange 


            //Act 
            var obj = _host.Services.GetRequiredService<PrintService>();

            //Assert
            obj.Should().NotBeNull();

        }

        [Fact]
        public void ShouldGenerateStartupService()
        {
            //Arrange 


            //Act 
            var obj = _host.Services.GetRequiredService<StartupService>();

            //Assert
            obj.Should().NotBeNull();

        }

        [Fact]
        public void ShouldGenerateMaterialManagmentService()
        {
            //Arrange 


            //Act 
            var obj = _host.Services.GetRequiredService<MaterialManagmentService>();

            //Assert
            obj.Should().NotBeNull();

        }

        [Fact]
        public void ShouldGenerateCriticalEventProcessor()
        {
            //Arrange 


            //Act 
            var obj = _host.Services.GetRequiredService<HSe240Service.EventProcessors.AllEventsProcessor>();

            //Assert
            obj.Should().NotBeNull();

        }

        [Fact]
        public void ShouldRecoveryService()
        {
            //Arrange 


            //Act 
            var obj = _host.Services.GetRequiredService<RecoveryService>();

            //Assert
            obj.Should().NotBeNull();

        }

    }
}
