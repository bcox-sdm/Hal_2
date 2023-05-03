using AutoMapper;
using Bogus;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.API.Configurations.Automapper.Profiles;
using Essentium3D.Hse240.API.Services;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models;
using Essentium3D.Hse240.Services;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Internal.Domain.Model.DTO;
using Essentium3D.Storage.Context;
using Essentium3D.Storage.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Essentium3D.Storage.Repository;
using FluentAssertions;
using Google.Protobuf.WellKnownTypes;
using Microsoft.Data.Sqlite;
using Moq;
using Realms;
using Stateless;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Test.API.gRPC
{
    public class GeneralServiceTest
    {
        private readonly Mock<IMapper> _mapper;
        private readonly Mock<IPrinterMaterialSetupConfigurationService> _MockPrinterMaterialSetupConfigurationService;

        private readonly PrinterDBContext _dbContext;
        private readonly Faker<PrinterModelDTO> _fakerPrinterModelDTO;
       private string connectionString = $"DataSource={Guid.NewGuid().ToString()};mode=memory;cache=shared";
        private SqliteConnection keepAliveConnection;

        public GeneralServiceTest() {
            _mapper= new Mock<IMapper>();
            _MockPrinterMaterialSetupConfigurationService = new Mock<IPrinterMaterialSetupConfigurationService>();
            keepAliveConnection = new SqliteConnection(connectionString);
            keepAliveConnection.Open();
            _dbContext = new PrinterDBContext(connectionString);
            _dbContext.Database.EnsureCreated();

            _fakerPrinterModelDTO = new Faker<PrinterModelDTO>()
                                        .RuleFor(D=>D.Model,f=>f.Random.String2(20))
                                        .RuleFor(D => D.Description, f => f.Random.String2(20))
                                        .RuleFor(D => D.BedTypeID, f => f.Random.String2(20))
                                        .RuleFor(D => D.BedType, f => f.Random.String2(20));
        }
        
        [Fact]
        public void ShouldCreateTheObject()
        {
            //Arrange 
            GeneralService obj;
            var mockHse240 = new Mock<IHse240>();

            //Act 
            obj = new GeneralService(mockHse240.Object, _mapper.Object, _MockPrinterMaterialSetupConfigurationService.Object);

            //Assert
            obj.Should().NotBeNull();

        }


        [Fact]
        public async Task GetVersion_ShouldCallGetVersionGeneralService()
        {
            //Arrange 
            GeneralService obj;
            var hse240 = new Mock<IProduct>();
            hse240.Setup(m => m.GetVersions()).Returns(new Dictionary<string, Version>());
            obj = new GeneralService(hse240.Object, _mapper.Object, _MockPrinterMaterialSetupConfigurationService.Object);

            //Act 
            var result = await obj.GetVersion(null,null);

            //Assert
            result.Should().NotBeNull();
            result.Controller.Should().NotBeNull();
            result.UserPrograms.Should().NotBeNull();
            result.IOBoard.Should().NotBeNull();
            result.InterfaceBoard.Should().NotBeNull();
            result.EssentiumFunction.Should().NotBeNull();
            result.MaterialMaster.Should().NotBeNull();
        }

        [Fact]
        public async Task GetConfigPath_ShouldCallGetConfigPathGeneralService()
        {
            //Arrange 
            GeneralService obj;
            var hse240 = new Mock<IProduct>();
            var path = @"C:\Essentium\ConfigurationFiles";
            hse240.Setup(m => m.ConfigFilePath).Returns(path);
            obj = new GeneralService(hse240.Object, _mapper.Object, _MockPrinterMaterialSetupConfigurationService.Object);

            //Act 
            var result = await obj.GetConfigPath(null, null);

            //Assert
            result.Should().NotBeNull();
            result.Path.Should().Be(path);
        }


        [Fact]
        public async Task GetStorePrinterMaterialSetupConfiguration_ShouldCallGetService()
        {
            //Arrange 
            GeneralService obj;
            var hse240 = new Mock<IProduct>();
            _MockPrinterMaterialSetupConfigurationService.Setup(m => m.Get()).ReturnsAsync(_fakerPrinterModelDTO.Generate());
            obj = new GeneralService(hse240.Object, _mapper.Object, _MockPrinterMaterialSetupConfigurationService.Object);

            //Act 
            var result = await obj.GetStorePrinterMaterialSetupConfiguration(null, null);

            //Assert
            _MockPrinterMaterialSetupConfigurationService.Verify(m => m.Get(), Times.Once());
        }


        [Fact]
        public async Task StorePrinterMaterialSetupConfiguration_ShouldCallSaveService()
        {
            //Arrange 
            GeneralService obj;
            var hse240 = new Mock<IProduct>();
            _MockPrinterMaterialSetupConfigurationService.Setup(m => m.Save(It.IsAny<PrinterModelDTO>())).ReturnsAsync(_fakerPrinterModelDTO.Generate());
            obj = new GeneralService(hse240.Object, _mapper.Object, _MockPrinterMaterialSetupConfigurationService.Object);

            //Act 
            var result = await obj.StorePrinterMaterialSetupConfiguration(null, null);

            //Assert
            _MockPrinterMaterialSetupConfigurationService.Verify(m => m.Save(It.IsAny<PrinterModelDTO>()), Times.Once());
        }

    }
}
