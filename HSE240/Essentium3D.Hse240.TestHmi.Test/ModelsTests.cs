using Essentium3D.Hse240.TestHMI.Models;
using Essentium3D.Hse240.TestHMI.ViewModels;
using FluentAssertions;
using Moq;
using Xunit;
using static Essentium3D.Hse240.API.gRPC.StartupPrinterService;

namespace Essentium3D.Hse240.Test.TestHMI
{
    public class ModelsTests
    {

        [Fact]
        public void ShouldCreateHse240gRPCModel()
        {
            //Arrange 

            //var mockRepository =  new Mock<IRepository<LastExecutedStatus>>();

            var mockClient = new Mock<StartupPrinterServiceClient>();
            //Act 
            // need to set up mockClient
            //object obj1 = new Hse240gRPC(mockClient);

            //Assert
            //obj1.Should().NotBeNull();

        }

    }
}
