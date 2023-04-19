using AutoMapper;
using Bogus;
using Essentium3D.Hse240.TestHMI.Encapsulate;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Essentium3D.Hse240.API.gRPC.GeneralService;
using static Essentium3D.Hse240.API.gRPC.MaintenanceService;
using static Essentium3D.Hse240.API.gRPC.MaterialManagmentService;
using static Essentium3D.Hse240.API.gRPC.PrintService;
using static Essentium3D.Hse240.API.gRPC.StartupPrinterService;
using System.Windows;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.TestHMI.Profiles;
using Essentium3D.Hse240.TestHMI.ViewModels;
using FluentAssertions;
using Grpc.Core.Testing;
using Grpc.Core;
using System.Threading;
using Xunit;

namespace Essentium3D.Hse240.TestHmi.Test
{
    public class ViewModelTests_MachineSetup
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
        public ViewModelTests_MachineSetup()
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
        public async Task ParseMachineSetupParameters_MapAllElements()
        {
            //Arrange 
            var faker = new Faker();
            var fakerKeyValue = new Faker<KeyValue>()
                    .RuleFor(R=>R.Key,F=>F.Random.String2(15))
                    .RuleFor(R => R.Value, F => F.Random.Double());

            var fakerHead = new Faker<HeadSetup>()
                 .RuleFor(R => R.Material, F => F.Random.String2(15))
                 .RuleFor(R => R.Nozzle, F => F.Random.String2(5));
            MachineSetupParameters parameters = new MachineSetupParameters();
            parameters.Bed = new BedSetup();
            parameters.Bed.BedType = faker.Random.String2(19);
            parameters.Bed.Parameters.AddRange(fakerKeyValue.Generate(15));
            parameters.Chamber.AddRange(fakerKeyValue.Generate(16));
            parameters.Heads.AddRange(fakerHead.Generate(2));
            parameters.Heads[0].Parameters.AddRange(fakerKeyValue.Generate(faker.Random.Int(1,50)));
            parameters.Heads[1].Parameters.AddRange(fakerKeyValue.Generate(faker.Random.Int(1, 50)));

            MainViewModel mainViewModel = createModel();

            //Act 
            var result =  mainViewModel.ParseMachineSetupParameters(parameters);

            //Assert
            result.Should().NotBeNull();
            result.Bed.BedType.Should().Be(parameters.Bed.BedType);
            result.Bed.Parameters.Count().Should().Be(parameters.Bed.Parameters.Count);
            result.Chamber.Count().Should().Be(parameters.Chamber.Count);
            result.Heads.Count().Should().Be(2);
            int index = 0;
            result.Heads.ForEach(hd =>
            {
                hd.Material.Should().Be(parameters.Heads[index].Material);
                hd.Nozzle.Should().Be(parameters.Heads[index].Nozzle);
                hd.Parameters.Count().Should().Be(parameters.Heads[index].Parameters.Count);
                index++;
            });
        }

        [StaFact]
        public async Task ParseMachineSetupParameters_BedNull_ShouldMapAllElements()
        {
            //Arrange 
            var faker = new Faker();
            var fakerKeyValue = new Faker<KeyValue>()
                    .RuleFor(R => R.Key, F => F.Random.String2(15))
                    .RuleFor(R => R.Value, F => F.Random.Double());

            var fakerHead = new Faker<HeadSetup>()
                 .RuleFor(R => R.Material, F => F.Random.String2(15))
                 .RuleFor(R => R.Nozzle, F => F.Random.String2(5));
            MachineSetupParameters parameters = new MachineSetupParameters();
            parameters.Chamber.AddRange(fakerKeyValue.Generate(16));
            parameters.Heads.AddRange(fakerHead.Generate(2));
            parameters.Heads[0].Parameters.AddRange(fakerKeyValue.Generate(faker.Random.Int(1, 50)));
            parameters.Heads[1].Parameters.AddRange(fakerKeyValue.Generate(faker.Random.Int(1, 50)));

            MainViewModel mainViewModel = createModel();

            //Act 
            var result = mainViewModel.ParseMachineSetupParameters(parameters);

            //Assert
            result.Should().NotBeNull();
            result.Bed.BedType.Should().BeNullOrEmpty();
            result.Bed.Parameters.Count.Should().Be(0);
            result.Chamber.Count().Should().Be(parameters.Chamber.Count);
            result.Heads.Count().Should().Be(2);
            int index = 0;
            result.Heads.ForEach(hd =>
            {
                hd.Material.Should().Be(parameters.Heads[index].Material);
                hd.Nozzle.Should().Be(parameters.Heads[index].Nozzle);
                hd.Parameters.Count().Should().Be(parameters.Heads[index].Parameters.Count);
                index++;
            });
        }
    }
}
