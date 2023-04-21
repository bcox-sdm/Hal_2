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
using System.Windows.Controls;
using MahApps.Metro.Controls.Dialogs;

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
            mockDialogCoordinator.Setup(m => m.ShowConfirmation(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(true);
            MainViewModel mainViewModel = createModel();

            //Act 
            await mainViewModel.CleanWipeStationMethod(null);

            //Assert
            mockMaintenanceServiceClient.Verify(S => S.EnterAsync(It.Is<EnterMode>(d => d.Mode == MaintenanceModesEnum.WipeStation), null, null, CancellationToken.None), Times.Once());
            mainViewModel.MaintenanceMessageQueue.QueuedMessages.Count.Should().Be(1);
            mainViewModel.MaintenanceMessageQueue.QueuedMessages.First().Content.Should().Be("Please Remove, Empty, and Replace the Filament Purge Bucket");
        }

        [StaFact]
        public async Task CleanWipeStationMethod_ReturnOnCancel()
        {
            //Arrange 


            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockMaintenanceServiceClient.Setup(m => m.EnterAsync(It.Is<EnterMode>(d => d.Mode == MaintenanceModesEnum.WipeStation), null, null, CancellationToken.None)).Returns(fakeCall);
            mockDialogCoordinator.Setup(m => m.ShowConfirmation(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(false);
            MainViewModel mainViewModel = createModel();

            //Act 
            await mainViewModel.CleanWipeStationMethod(null);

            //Assert
            mockMaintenanceServiceClient.Verify(S => S.EnterAsync(It.Is<EnterMode>(d => d.Mode == MaintenanceModesEnum.WipeStation), null, null, CancellationToken.None), Times.Never());
           
        }

        [StaFact]
        public async Task ShowBedTypeDialogn_ShouldDisplayDialog()
        {
            //Arrange 
            mockDialogCoordinator.Setup(m => m.Show(It.IsAny<UserControl>()));

            MainViewModel mainViewModel = createModel();
            mainViewModel.PrinterMaterialSetupConfiguration = new TestHMI.ViewModels.PrinterConfiguration.PrinterMaterialSetupConfigurationLocalModel();

            //Act 
            await mainViewModel.ShowBedTypeDialog(null);

            //Assert
            mockDialogCoordinator.Verify(S => S.Show(It.IsAny<UserControl>()), Times.Once());

        }


        [StaFact]
        public async Task CancelBedTypeDialog_ShouldCloseDialog()
        {
            //Arrange 
            mockDialogCoordinator.Setup(m => m.Close(null));

            MainViewModel mainViewModel = createModel();
            mainViewModel.PrinterMaterialSetupConfiguration = new TestHMI.ViewModels.PrinterConfiguration.PrinterMaterialSetupConfigurationLocalModel();
            mainViewModel.PrinterMaterialSetupConfiguration.BedTypeID = "testID";
            await mainViewModel.ShowBedTypeDialog(null);
            mainViewModel.PrinterMaterialSetupConfiguration.BedTypeID = "testDD";
            //Act 
            mainViewModel.CancelBedTypeDialog(null);

            //Assert
            mockDialogCoordinator.Verify(S => S.Close(null), Times.Once());
            mainViewModel.PrinterMaterialSetupConfiguration.BedTypeID.Should().Be("testID");

        }


        [StaFact]
        public async Task SaveBedTypeDialog_ShouldCloseDialogAndStoreTheNewData()
        {
            //Arrange 
            var expectedResult = _printerMaterialSetupConfigurationFaker.Generate();
            mockDialogCoordinator.Setup(m => m.Close(null));
            MainViewModel mainViewModel = createModel();
            mainViewModel.PrinterMaterialSetupConfiguration = new TestHMI.ViewModels.PrinterConfiguration.PrinterMaterialSetupConfigurationLocalModel();
            mainViewModel.PrinterMaterialSetupConfiguration.BedTypeID = "testID";
            await mainViewModel.ShowBedTypeDialog(null);
            mainViewModel.PrinterMaterialSetupConfiguration.BedTypeID = "testDD";
            var fakeCall = TestCalls.AsyncUnaryCall<PrinterMaterialSetupConfiguration>(Task.FromResult(expectedResult), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            mockGeneralClient.Setup(m => m.StorePrinterMaterialSetupConfigurationAsync(Moq.It.IsAny<PrinterMaterialSetupConfiguration>(), null, null, CancellationToken.None)).Returns(fakeCall);


            var fakeCallValidateMetaData = TestCalls.AsyncUnaryCall<ValidateMetaDataResult>(Task.FromResult(new ValidateMetaDataResult() ), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            mockGeneralClient.Setup(m => m.ValidateMetaDataAsync(Moq.It.IsAny<MachineSetupParameters>(), null, null, CancellationToken.None)).Returns(fakeCallValidateMetaData);
            
            //Act 
            await mainViewModel.SaveBedTypeDialog(null);

            //Assert
            mockGeneralClient.Verify(S => S.StorePrinterMaterialSetupConfigurationAsync(Moq.It.IsAny<PrinterMaterialSetupConfiguration>(), null, null, CancellationToken.None), Times.Once());
            mockDialogCoordinator.Verify(S => S.Close(null), Times.Once());
            mainViewModel.PrinterMaterialSetupConfiguration.BedTypeID.Should().Be(expectedResult.BedTypeID);

        }
    }
}
