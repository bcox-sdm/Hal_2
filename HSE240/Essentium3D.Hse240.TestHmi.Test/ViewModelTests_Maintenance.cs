using Essentium3D.Hse240.TestHMI.ViewModels;
using Essentium3D.Internal.Domain.Enums;
using Grpc.Core.Testing;
using Grpc.Core;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Essentium3D.Hse240.API.gRPC;
using AutoMapper;
using Bogus;
using Essentium3D.Hse240.TestHMI.Encapsulate;
using static Essentium3D.Hse240.API.gRPC.GeneralService;
using static Essentium3D.Hse240.API.gRPC.MaintenanceService;
using static Essentium3D.Hse240.API.gRPC.MaterialManagmentService;
using static Essentium3D.Hse240.API.gRPC.PrintService;
using static Essentium3D.Hse240.API.gRPC.StartupPrinterService;
using System.Windows;
using Essentium3D.Hse240.TestHMI.Profiles;
using System.Threading;
using FluentAssertions;

namespace Essentium3D.Hse240.TestHmi.Test
{
    public class ViewModelTests_Maintenance
    {
        private readonly Faker<PrinterMaterialSetupConfiguration> _printerMaterialSetupConfigurationFaker;
        private readonly Mock<StartupPrinterServiceClient> mockClient = new Mock<StartupPrinterServiceClient>();
        private readonly Mock<GeneralServiceClient> mockGeneralClient = new Mock<GeneralServiceClient>();
        private readonly Mock<MaintenanceServiceClient> mockMaintenanceServiceClient = new Mock<MaintenanceServiceClient>();
        private readonly Mock<IDialogHostEncapsulate> mockDialogCoordinator = new Mock<IDialogHostEncapsulate>();
        private readonly Mock<PrintServiceClient> mockPrintServiceClient = new Mock<PrintServiceClient>();
        private readonly Mock<MaterialManagmentServiceClient> mockMaterialManagmentServiceClient = new Mock<MaterialManagmentServiceClient>();
        private readonly ResourceDictionary _resourceDictionary;
        private readonly IMapper _mapper;
        public ViewModelTests_Maintenance()
        {
            _resourceDictionary = new ResourceDictionary();
            _printerMaterialSetupConfigurationFaker = new Faker<PrinterMaterialSetupConfiguration>();
            var configuration = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<PrinterConfigurationProfile>();
            });
            _mapper = configuration.CreateMapper();
        }

        private MainViewModel createModel()
        {
            return new MainViewModel(mockMaintenanceServiceClient.Object, mockGeneralClient.Object, mockClient.Object, mockPrintServiceClient.Object, mockMaterialManagmentServiceClient.Object, mockDialogCoordinator.Object, _resourceDictionary, null, _mapper);
        }


        [StaFact]
        public async Task CleanWipeStationMethod_EnterAsync()
        {
            //Arrange 
          

            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockMaintenanceServiceClient.Setup(m => m.EnterAsync(It.Is<EnterMode>(d=>d.Mode == MaintenanceModesEnum.WipeStation), null, null, CancellationToken.None)).Returns(fakeCall);

            MainViewModel mainViewModel = createModel();

            //Act 
            await mainViewModel.CleanWipeStationMethod(null);

            //Assert
            mockMaintenanceServiceClient.Verify(S => S.EnterAsync(It.Is<EnterMode>(d => d.Mode == MaintenanceModesEnum.WipeStation), null, null, CancellationToken.None), Times.Once());
            mainViewModel.MaintenanceMessageQueue.QueuedMessages.Count.Should().Be(1);
            mainViewModel.MaintenanceMessageQueue.QueuedMessages.First().Content.Should().Be("Please Remove, Empty, and Replace the Filament Purge Bucket");
        }
    }
}
